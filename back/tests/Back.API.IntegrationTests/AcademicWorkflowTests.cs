using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Back.Application.DTOs.Aluno;
using Back.Application.DTOs.Auth;
using Back.Application.DTOs.Turma;
using Back.Application.UseCases.Aluno;
using Back.Domain.Entities.Certificado;
using Back.Infrastructure.Persistence.Context;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.SignalR.Client;

namespace Back.API.IntegrationTests;

[Collection("Integration")]
public class AcademicWorkflowTests(CustomWebApplicationFactory factory)
{
    private const string Password = "Workflow@2026!";
    private static readonly byte[] Pdf = Encoding.UTF8.GetBytes("%PDF-1.7\ncomprovante sintetico\n%%EOF");

    [Fact]
    public async Task Turma_Restringe_Codigo_Inativo_Rotaciona_Acesso_E_Remove_Aluno_Em_Cascata()
    {
        using var admin = await factory.CreateAdminClientAsync();
        var course = await CreateCourse(admin);
        using var coordinator = await CreateCoordinator(admin, course);
        var turma = await CreateTurma(coordinator, course);

        var publicTurma = await Json(await coordinator.GetAsync($"/api/turma/verificar/{turma.Codigo}"));
        publicTurma.GetProperty("periodo").GetString().Should().Be("2024.1");
        var disabled = await Json(await coordinator.PatchAsync($"/api/turma/{turma.Id}/codigo/toggle", null));
        disabled.GetProperty("codigoAtivo").GetBoolean().Should().BeFalse();
        using (var denied = await coordinator.GetAsync($"/api/turma/verificar/{turma.Codigo}"))
            denied.StatusCode.Should().Be(HttpStatusCode.NotFound);
        await Ok(await coordinator.PatchAsync($"/api/turma/{turma.Id}/codigo/toggle", null));
        var reset = await Json(await coordinator.PatchAsync($"/api/turma/{turma.Id}/codigo/reset", null));
        var code = reset.GetProperty("codigo").GetString()!;
        code.Should().NotBe(turma.Codigo);
        using (var old = await coordinator.GetAsync($"/api/turma/verificar/{turma.Codigo}"))
            old.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var student = await RegisterStudent(turma with { Codigo = code });
        using var studentClient = await LoginStudent(student.Email);
        var me = await Json(await studentClient.GetAsync("/api/aluno/meu-detalhado"));
        me.ToString().Should().Contain(student.Id.ToString());
        (await Json(await coordinator.GetAsync($"/api/turma/{code}/alunos"))).ToString()
            .Should().Contain(student.Id.ToString());
        (await Json(await coordinator.GetAsync($"/api/turma/curso/{course}"))).ToString()
            .Should().Contain(turma.Id.ToString());
        (await Json(await coordinator.GetAsync("/api/turma"))).ToString()
            .Should().Contain(turma.Id.ToString());
        await Ok(await coordinator.PutAsJsonAsync($"/api/turma/{code}", new
        {
            periodo = "2024.2", turno = "manhã", possuiExtensao = false, cursoId = course
        }));
        (await Json(await coordinator.GetAsync($"/api/turma/{turma.Id}"))).ToString()
            .Should().Contain("2024.2");
        await Ok(await coordinator.DeleteAsync($"/api/turma/{turma.Id}"));
        using var revoked = await studentClient.GetAsync("/api/aluno/meu-detalhado");
        revoked.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await db.Alunos.AnyAsync(a => a.Id == student.Id)).Should().BeFalse();
    }

    [Fact]
    public async Task Certificado_Preserva_Arquivo_Valida_Correcao_E_Conclui_Horas_Sem_Duplicar()
    {
        using var admin = await factory.CreateAdminClientAsync();
        var course = await CreateCourse(admin);
        using var coordinator = await CreateCoordinator(admin, course);
        var turma = await CreateTurma(coordinator, course);
        var student = await RegisterStudent(turma);
        using var client = await LoginStudent(student.Email);
        var activity = await CreateActivity(coordinator);
        var certificate = await Upload(client, student.Id, activity, 10);
        var persisted = await Json(await client.GetAsync($"/api/certificado/{certificate}"));
        persisted.GetProperty("dataInicio").GetDateTime().Should()
            .Be(new DateTime(2024, 3, 1, 0, 0, 0, DateTimeKind.Utc));

        using (var download = await client.GetAsync($"/api/certificado/{certificate}/anexo"))
        {
            download.StatusCode.Should().Be(HttpStatusCode.OK);
            download.Content.Headers.ContentType!.MediaType.Should().Be("application/pdf");
            (await download.Content.ReadAsByteArrayAsync()).Should().Equal(Pdf);
        }
        using (var update = CertificateForm(student.Id, activity, 8, title: "Título corrigido"))
            await Ok(await client.PutAsync($"/api/certificado/{certificate}", update));
        (await Json(await client.GetAsync($"/api/certificado/{certificate}")))
            .GetProperty("tituloAtividade").GetString().Should().Be("Título corrigido");
        using (var invalid = await coordinator.PatchAsJsonAsync($"/api/certificado/{certificate}/aprovar", new { novaCargaHoraria = 9 }))
            invalid.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        await Ok(await coordinator.PatchAsJsonAsync($"/api/certificado/{certificate}/aprovar", new { novaCargaHoraria = 5 }));
        await Ok(await coordinator.PatchAsync($"/api/certificado/{certificate}/aprovar", null));

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var saved = await db.Certificados.SingleAsync(c => c.Id == certificate);
            saved.CargaHorariaOriginal.Should().Be(8);
            saved.CargaHoraria.Should().Be(5);
            saved.CargaHorariaCorrigida.Should().BeTrue();
            (await db.AlunoAtividades.Where(a => a.AlunoId == student.Id).SumAsync(a => a.HorasConcluidas))
                .Should().Be(5);
        }
        var second = await Upload(client, student.Id, activity, 5);
        await Ok(await coordinator.PatchAsync($"/api/certificado/{second}/aprovar", null));
        (await Json(await coordinator.GetAsync("/api/aluno/concluidos/complementar"))).ToString()
            .Should().Contain(student.Id.ToString());
        (await Json(await coordinator.GetAsync("/api/aluno/resumo-horas"))).ToString()
            .Should().Contain(student.Id.ToString());
        (await Json(await coordinator.GetAsync("/api/aluno/pendencias-download/contagem"))).ToString()
            .Should().Contain("1");
        await Ok(await coordinator.PatchAsync($"/api/aluno/{student.Id}/marcar-download/complementar", null));
        (await Json(await client.GetAsync("/api/certificado/me"))).ToString().Should().Contain(certificate.ToString());
        (await Json(await client.GetAsync("/api/certificado/periodos-validos"))).ToString().Should().Contain("2024.1");
        (await Json(await coordinator.GetAsync($"/api/certificado/por-curso/{course}"))).ToString()
            .Should().Contain(certificate.ToString());
        factory.Emails.Messages.Count(m => m.Recipient == "secretaria@integration.invalid" && m.Html.Contains(student.Name))
            .Should().Be(1);
        using var protectedCertificate = await coordinator.DeleteAsync($"/api/certificado/{certificate}");
        protectedCertificate.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var preserved = await client.GetAsync($"/api/certificado/{certificate}/anexo");
        preserved.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Certificado_Nao_Pode_Ser_Enviado_Editado_Ou_Baixado_Por_Outro_Aluno()
    {
        using var admin = await factory.CreateAdminClientAsync();
        var course = await CreateCourse(admin);
        using var coordinator = await CreateCoordinator(admin, course);
        var turma = await CreateTurma(coordinator, course);
        var first = await RegisterStudent(turma);
        var other = await RegisterStudent(turma);
        using var owner = await LoginStudent(first.Email);
        using var stranger = await LoginStudent(other.Email);
        var activity = await CreateActivity(coordinator);
        var certificate = await Upload(owner, first.Id, activity, 5);
        using (var forged = CertificateForm(first.Id, activity, 5))
        using (var denied = await stranger.PostAsync("/api/certificado", forged))
            denied.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        using (var denied = await stranger.GetAsync($"/api/certificado/{certificate}/anexo"))
            denied.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        using (var forged = CertificateForm(other.Id, activity, 5))
        using (var denied = await stranger.PutAsync($"/api/certificado/{certificate}", forged))
            denied.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        using (var invalid = await coordinator.PatchAsJsonAsync($"/api/certificado/{certificate}/reprovar", new { justificativa = "" }))
            invalid.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        await Ok(await coordinator.PatchAsJsonAsync($"/api/certificado/{certificate}/reprovar", new { justificativa = "Documento incompleto" }));
        var rejected = await Json(await owner.GetAsync($"/api/certificado/{certificate}"));
        rejected.ToString().Should().Contain("Documento incompleto");
        using (var change = CertificateForm(first.Id, activity, 5))
            await Ok(await owner.PutAsync($"/api/certificado/{certificate}", change));
        var resubmitted = await Json(await owner.GetAsync($"/api/certificado/{certificate}"));
        resubmitted.GetProperty("status").GetInt32().Should().Be((int)StatusCertificado.PENDENTE);
        await Ok(await coordinator.DeleteAsync($"/api/certificado/{certificate}"));
        using (var missing = await owner.GetAsync($"/api/certificado/{certificate}/anexo"))
            missing.StatusCode.Should().Be(HttpStatusCode.NotFound);
        await Ok(await coordinator.PatchAsync($"/api/aluno/{first.Id}/toggle-status", null));
        using var suspended = await owner.GetAsync("/api/certificado/me");
        suspended.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Theory]
    [InlineData("turma")]
    [InlineData("certificado")]
    public async Task Notificacoes_Recusam_Conexao_Anonima(string hub)
    {
        using var client = factory.CreateClient();
        using var response = await client.PostAsync($"/hubs/{hub}/negotiate?negotiateVersion=1", null);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Notificacoes_Entregam_Aluno_E_Certificado_Ao_Coordenador_Autenticado()
    {
        using var admin = await factory.CreateAdminClientAsync();
        var course = await CreateCourse(admin);
        using var coordinator = await CreateCoordinator(admin, course);
        var turma = await CreateTurma(coordinator, course);
        await using var turmaHub = Connect(coordinator, "turma");
        await using var certificateHub = Connect(coordinator, "certificado");
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await turmaHub.StartAsync(timeout.Token);
        await certificateHub.StartAsync(timeout.Token);
        var enrollment = new TaskCompletionSource<Guid>(TaskCreationOptions.RunContinuationsAsynchronously);
        var certificate = new TaskCompletionSource<Guid>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var onEnrollment = turmaHub.On<Guid>("AlunosAlterados", id => { enrollment.TrySetResult(id); });
        using var onCertificate = certificateHub.On<Guid>("NovoCertificado", id => { certificate.TrySetResult(id); });
        await turmaHub.InvokeAsync("EntrarTurma", turma.Id.ToString().ToUpperInvariant(), timeout.Token);
        await certificateHub.InvokeAsync("EntrarCurso", course.ToString().ToUpperInvariant(), timeout.Token);

        var student = await RegisterStudent(turma);
        (await enrollment.Task.WaitAsync(timeout.Token)).Should().Be(turma.Id);
        using var studentClient = await LoginStudent(student.Email);
        var activity = await CreateActivity(coordinator);
        await Upload(studentClient, student.Id, activity, 5);
        (await certificate.Task.WaitAsync(timeout.Token)).Should().Be(course);
        await turmaHub.InvokeAsync("SairTurma", turma.Id.ToString(), timeout.Token);
        await certificateHub.InvokeAsync("SairCurso", course.ToString(), timeout.Token);
    }

    [Fact]
    public async Task Notificacoes_Impedem_Assinar_Grupos_De_Outro_Curso()
    {
        using var admin = await factory.CreateAdminClientAsync();
        var course = await CreateCourse(admin);
        using var coordinator = await CreateCoordinator(admin, course);
        var otherCourse = await CreateCourse(admin);
        using var otherCoordinator = await CreateCoordinator(admin, otherCourse);
        var otherTurma = await CreateTurma(otherCoordinator, otherCourse);
        await using var turmaHub = Connect(coordinator, "turma");
        await using var certificateHub = Connect(coordinator, "certificado");
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        await turmaHub.StartAsync(timeout.Token);
        await certificateHub.StartAsync(timeout.Token);
        Func<Task> foreignTurma = () => turmaHub.InvokeAsync("EntrarTurma", otherTurma.Id.ToString(), timeout.Token);
        Func<Task> foreignCourse = () => certificateHub.InvokeAsync("EntrarCurso", otherCourse.ToString(), timeout.Token);
        Func<Task> invalid = () => certificateHub.InvokeAsync("EntrarCurso", "invalido", timeout.Token);
        await foreignTurma.Should().ThrowAsync<HubException>();
        await foreignCourse.Should().ThrowAsync<HubException>();
        await invalid.Should().ThrowAsync<HubException>();
    }

    [Fact]
    public async Task Coordenacao_Administra_Lembretes_E_Nao_Altera_Lembrete_De_Outro_Curso()
    {
        using var admin = await factory.CreateAdminClientAsync();
        var course = await CreateCourse(admin);
        using var coordinator = await CreateCoordinator(admin, course);
        var me = await Json(await coordinator.GetAsync("/api/coordenador/me"));
        me.GetProperty("nome").GetString().Should().Be("Coordenador sintético");
        string email;
        using (var scope = factory.Services.CreateScope())
            email = (await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>()
                .Coordenadores.Where(c => c.CursoId == course).Select(c => c.Email).SingleAsync())!;
        var detail = await Json(await admin.GetAsync($"/api/curso/{course}"));
        detail.GetProperty("maximoHorasComplementar").GetInt32().Should().Be(10);
        await Ok(await admin.PutAsJsonAsync($"/api/curso/{course}", new
        {
            nomeCurso = "Curso atualizado " + course.ToString("N"), maximoHorasComplementar = 15,
            duracaoEmPeriodos = 10, campusId = detail.GetProperty("campusId").GetGuid()
        }));
        (await Json(await admin.GetAsync("/api/curso/resumo"))).ToString().Should().Contain(course.ToString());
        await Ok(await coordinator.PutAsJsonAsync("/api/coordenador/me", new
        {
            nome = "Coordenador atualizado", email, numeroPortaria = "002/2026", dou = "2026-12-01"
        }));
        using var refreshed = await Login(email);
        var created = await Json(await refreshed.PostAsJsonAsync("/api/lembreteemail", new
        {
            data = DateTime.UtcNow.Date.AddDays(2), mensagem = " Lembrete sintético "
        }));
        var reminder = created.GetProperty("id").GetGuid();
        await Ok(await refreshed.PutAsJsonAsync($"/api/lembreteemail/{reminder}", new
        {
            data = DateTime.UtcNow.Date.AddDays(3), mensagem = "Atualizado"
        }));
        (await Json(await refreshed.GetAsync("/api/lembreteemail"))).ToString().Should().Contain("Atualizado");
        using (var invalid = await refreshed.PostAsJsonAsync("/api/lembreteemail", new { data = DateTime.UtcNow.Date.AddDays(-1) }))
            invalid.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var other = await CreateCourse(admin);
        using var outsider = await CreateCoordinator(admin, other);
        using (var denied = await outsider.PutAsJsonAsync($"/api/lembreteemail/{reminder}", new { data = DateTime.UtcNow.Date.AddDays(4) }))
            denied.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        using (var denied = await outsider.DeleteAsync($"/api/lembreteemail/{reminder}"))
            denied.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        await Ok(await refreshed.DeleteAsync($"/api/lembreteemail/{reminder}"));
        var coordinatorRecord = await Json(await admin.GetAsync($"/api/coordenador/por-curso/{course}"));
        var coordinatorId = coordinatorRecord.GetProperty("id").GetGuid();
        await Ok(await admin.PutAsJsonAsync($"/api/coordenador/{coordinatorId}", new
        {
            nome = "Coordenador administrado", email, numeroPortaria = "003/2026", dou = "2026-12-02", cursoId = course
        }));
        await Ok(await admin.DeleteAsync($"/api/coordenador/{coordinatorId}"));
        await Ok(await admin.DeleteAsync($"/api/curso/{course}"));
        using var deleted = await admin.GetAsync($"/api/curso/{course}");
        deleted.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Coordenacao_Atualiza_Aluno_Detecta_Risco_E_Revoga_Acesso_Apos_Remocao()
    {
        using var admin = await factory.CreateAdminClientAsync();
        var course = await CreateCourse(admin);
        using var coordinator = await CreateCoordinator(admin, course);
        var turma = await CreateTurma(coordinator, course);
        var student = await RegisterStudent(turma);
        using var originalSession = await LoginStudent(student.Email);
        (await Json(await coordinator.GetAsync("/api/aluno/risco?percentualMaximo=50"))).ToString()
            .Should().Contain(student.Id.ToString());
        using (var invalid = await coordinator.GetAsync("/api/aluno/risco?percentualMaximo=101"))
            invalid.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var newTurma = await CreateTurma(coordinator, course, "2025.1");
        await Ok(await coordinator.PutAsJsonAsync($"/api/aluno/{student.Id}", new
        {
            nome = "Aluno atualizado", email = student.Email, matricula = "2026000123", turmaId = newTurma.Id
        }));
        using var refreshed = await LoginStudent(student.Email);
        (await Json(await refreshed.GetAsync("/api/aluno/meu-detalhado")))
            .GetProperty("turmaId").GetGuid().Should().Be(newTurma.Id);
        (await Json(await coordinator.GetAsync($"/api/aluno/{student.Id}"))).ToString().Should().Contain("Aluno atualizado");
        (await Json(await coordinator.GetAsync($"/api/aluno/{student.Id}/detalhado"))).ToString().Should().Contain("2026000123");
        await Ok(await coordinator.DeleteAsync($"/api/aluno/{student.Id}"));
        using var revoked = await refreshed.GetAsync("/api/aluno/meu-detalhado");
        revoked.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        (await db.Users.AnyAsync(u => u.Email == student.Email)).Should().BeFalse();
    }

    [Theory]
    [InlineData("naoverificado@discente.ifpe.edu.br", false)]
    [InlineData("visitante@example.invalid", true)]
    [InlineData("novo.professor@ifpe.edu.br", true)]
    public async Task Google_Nao_Concede_Acesso_Sem_Verificacao_Dominio_Ou_Cadastro_Autorizado(string email, bool verified)
    {
        using var client = factory.CreateClient();
        using var response = await client.PostAsJsonAsync("/api/auth/google-login", new
        {
            idToken = factory.Google.Issue(email, verified: verified)
        });
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var body = await response.Content.ReadAsStringAsync();
        body.Should().NotContain("registrationTicket");
        body.Should().NotContain("accessToken");
    }

    private HubConnection Connect(HttpClient client, string hub) =>
        new HubConnectionBuilder().WithUrl($"http://localhost/hubs/{hub}", options =>
        {
            options.Transports = HttpTransportType.LongPolling;
            options.AccessTokenProvider = () => Task.FromResult(client.DefaultRequestHeaders.Authorization?.Parameter);
            options.HttpMessageHandlerFactory = _ => factory.Server.CreateHandler();
        }).Build();

    private async Task<Guid> CreateCourse(HttpClient admin)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var campus = await db.Campi.Select(c => c.Id).FirstAsync();
        var result = await Json(await admin.PostAsJsonAsync("/api/curso", new
        {
            nomeCurso = "Curso " + Guid.NewGuid().ToString("N"), campusId = campus,
            maximoHorasComplementar = 10, duracaoEmPeriodos = 8
        }));
        return result.GetProperty("id").GetGuid();
    }

    private async Task<HttpClient> CreateCoordinator(HttpClient admin, Guid course)
    {
        var email = $"coord.{Guid.NewGuid():N}@ifpe.edu.br";
        await Ok(await admin.PostAsJsonAsync("/api/coordenador/convite", new { email, cursoId = course }));
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var token = await db.Convites.Where(c => c.Email == email).Select(c => c.Token).SingleAsync();
        await Ok(await admin.PostAsJsonAsync("/api/coordenador/cadastrar", new
        {
            nome = "Coordenador sintético", numeroPortaria = "TESTE", dou = "2026-01-10",
            email, senha = Password, token
        }));
        return await Login(email);
    }

    private static async Task<TurmaResponse> CreateTurma(HttpClient coordinator, Guid course, string period = "2024.1")
    {
        using var result = await coordinator.PostAsJsonAsync("/api/turma", new CreateTurmaRequest(period, "noite", true, 5, course));
        result.IsSuccessStatusCode.Should().BeTrue(await result.Content.ReadAsStringAsync());
        return (await result.Content.ReadFromJsonAsync<TurmaResponse>())!;
    }

    private async Task<(Guid Id, string Email, string Name)> RegisterStudent(TurmaResponse turma)
    {
        var id = Guid.NewGuid().ToString("N");
        var email = $"aluno.{id}@discente.ifpe.edu.br";
        var name = "Aluno " + id;
        using var anonymous = factory.CreateClient();
        var firstAccess = await Json(await anonymous.PostAsJsonAsync("/api/auth/google-login", new
        {
            idToken = factory.Google.Issue(email, name)
        }));
        firstAccess.GetProperty("requiresRegistration").GetBoolean().Should().BeTrue();
        firstAccess.GetProperty("token").ValueKind.Should().Be(JsonValueKind.Null);
        var ticket = firstAccess.GetProperty("registrationTicket").GetString()!;
        var student = await Json(await anonymous.PostAsJsonAsync("/api/auth/google-register",
            new CreateAlunoGoogleRequest(ticket, name, id, turma.Codigo)));
        factory.Emails.Messages.Should().NotContain(m => m.Recipient == email);
        return (student.GetProperty("id").GetGuid(), email, name);
    }

    private async Task<HttpClient> LoginStudent(string email)
    {
        var client = factory.CreateClient();
        using var response = await client.PostAsJsonAsync("/api/auth/google-login", new { idToken = factory.Google.Issue(email) });
        response.IsSuccessStatusCode.Should().BeTrue(await response.Content.ReadAsStringAsync());
        var session = (await response.Content.ReadFromJsonAsync<GoogleLoginResponseDto>())!;
        session.Token.Should().NotBeNullOrEmpty();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.Token);
        return client;
    }

    private async Task<HttpClient> Login(string email)
    {
        var client = factory.CreateClient();
        using var response = await client.PostAsJsonAsync("/api/auth/login", new { email, senha = Password });
        response.EnsureSuccessStatusCode();
        var session = (await response.Content.ReadFromJsonAsync<LoginResponseDto>())!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", session.Token);
        return client;
    }

    private static async Task<Guid> CreateActivity(HttpClient coordinator)
    {
        var result = await Json(await coordinator.PostAsJsonAsync("/api/atividade", new
        {
            nome = "Atividade sintética", grupo = "G1", categoria = "Curso", categoriaKey = "curso",
            cargaMaximaSemestral = 20, cargaMaximaCurso = 20, tipo = 1
        }));
        return result.GetProperty("atividadeId").GetGuid();
    }

    private static async Task<Guid> Upload(HttpClient student, Guid aluno, Guid activity, int hours)
    {
        using var form = CertificateForm(aluno, activity, hours);
        var result = await Json(await student.PostAsync("/api/certificado", form));
        return result.GetProperty("certificadoId").GetGuid();
    }

    private static MultipartFormDataContent CertificateForm(Guid aluno, Guid activity, int hours, string title = "Certificado sintético")
    {
        var form = new MultipartFormDataContent();
        var fields = new Dictionary<string, string>
        {
            ["TituloAtividade"] = title, ["Instituicao"] = "IFPE", ["Local"] = "Campus",
            ["Categoria"] = "Curso", ["Grupo"] = "G1", ["PeriodoLetivo"] = "2024.1",
            ["CargaHoraria"] = hours.ToString(), ["DataInicio"] = "2024-03-01", ["DataFim"] = "2024-03-01",
            ["TotalPeriodos"] = "1", ["Descricao"] = "Evidência sintética de integração",
            ["AlunoId"] = aluno.ToString(), ["AtividadeId"] = activity.ToString(), ["Tipo"] = "COMPLEMENTAR"
        };
        foreach (var (key, value) in fields) form.Add(new StringContent(value), key);
        var file = new ByteArrayContent(Pdf);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        form.Add(file, "Anexo", "comprovante.pdf");
        return form;
    }

    private static async Task<JsonElement> Json(HttpResponseMessage response)
    {
        using (response)
        {
            var body = await response.Content.ReadAsStringAsync();
            response.IsSuccessStatusCode.Should().BeTrue(body);
            using var document = JsonDocument.Parse(body);
            return document.RootElement.Clone();
        }
    }

    private static async Task Ok(HttpResponseMessage response)
    {
        using (response)
            response.IsSuccessStatusCode.Should().BeTrue(await response.Content.ReadAsStringAsync());
    }
}
