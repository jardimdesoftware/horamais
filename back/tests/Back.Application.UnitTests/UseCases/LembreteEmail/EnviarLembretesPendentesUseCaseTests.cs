using Back.Application.Exceptions;
using Back.Application.Interfaces;
using Back.Application.Interfaces.Repositories;
using Back.Application.UseCases.LembreteEmail;
using Back.Domain.Entities.Aluno;
using DomainLembrete = Back.Domain.Entities.LembreteEmail.LembreteEmail;
using Back.Domain.Entities.LimiteHorasAluno;
using Moq;

namespace Back.Application.UnitTests.UseCases.LembreteEmail;

public class EnviarLembretesPendentesUseCaseTests
{
    private readonly Mock<ILembreteEmailRepository> _lembretes = new();
    private readonly Mock<IAlunoRepository> _alunos = new();
    private readonly Mock<ILimiteHorasAlunoRepository> _limites = new();
    private readonly Mock<IEmailService> _email = new();
    private readonly Mock<IEmailTemplateService> _template = new();
    private readonly DomainLembrete _lembrete = new()
    { Id = Guid.NewGuid(), CursoId = Guid.NewGuid(), Data = DateTime.UtcNow.Date };

    public EnviarLembretesPendentesUseCaseTests()
    {
        _lembretes.Setup(r => r.GetPendentesAteAsync(It.IsAny<DateTime>())).ReturnsAsync(new[] { _lembrete });
        _limites.Setup(r => r.GetAllAsync()).ReturnsAsync(Array.Empty<LimiteHorasAluno>());
        _alunos.Setup(r => r.GetAlunosPorCursoComDetalhesAsync(_lembrete.CursoId)).ReturnsAsync(new[]
        {
            new AlunoBuilder().WithId(Guid.NewGuid()).WithNome("Primeiro").WithEmail("um@example.invalid").Build(),
            new AlunoBuilder().WithId(Guid.NewGuid()).WithNome("Segundo").WithEmail("dois@example.invalid").Build()
        });
        _template.Setup(r => r.RenderLembretePendencia(It.IsAny<string>(), It.IsAny<string>())).Returns("Fixture");
    }

    private EnviarLembretesPendentesUseCase Create() => new(_lembretes.Object, _alunos.Object,
        _limites.Object, _email.Object, _template.Object);

    [Fact]
    public async Task Falha_De_Transporte_Individual_Nao_Interrompe_Demais_Destinatarios()
    {
        _email.Setup(e => e.EnviarEmailAsync("um@example.invalid", It.IsAny<string>(), It.IsAny<string>()))
            .ThrowsAsync(new EmailDeliveryException(new IOException("rede indisponível")));
        var count = await Create().ExecuteAsync();
        Assert.Equal(1, count);
        _email.Verify(e => e.EnviarEmailAsync("dois@example.invalid", It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        _lembretes.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Theory]
    [InlineData("config")]
    [InlineData("cancel")]
    [InlineData("fatal")]
    public async Task Falhas_Nao_Relacionadas_A_Transporte_Propagam_Sem_Marcar_Lembrete(string scenario)
    {
        Exception error = scenario switch
        {
            "config" => new InvalidOperationException("configuração ausente"),
            "cancel" => new OperationCanceledException(),
            _ => new OutOfMemoryException("falha simulada")
        };
        _email.Setup(e => e.EnviarEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ThrowsAsync(error);
        var observed = await Record.ExceptionAsync(() => Create().ExecuteAsync());
        Assert.Same(error, observed);
        Assert.False(_lembrete.Enviado);
        _lembretes.Verify(r => r.UpdateAsync(It.IsAny<DomainLembrete>()), Times.Never);
        _lembretes.Verify(r => r.SaveChangesAsync(), Times.Never);
    }
}
