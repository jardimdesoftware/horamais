using Back.Infrastructure.Services;
using FluentAssertions;

namespace Back.API.IntegrationTests;

public class EmailTemplateTests
{
    [Fact]
    public void Templates_Codificam_Conteudo_Nao_Confiavel_Sem_Injetar_HTML()
    {
        const string input = "<img src=x onerror=alert(1)> & conteúdo";
        var templates = new EmailTemplateService();
        var messages = new[]
        {
            templates.RenderConviteCoordenador("https://example.invalid/" + input),
            templates.RenderResetSenha(input, "123456"),
            templates.RenderVerificacaoEmail(input, "123456"),
            templates.RenderLembretePendencia(input, input),
            templates.RenderConclusaoCargaSecretaria(input, input, "Extensão", 10, 10)
        };
        foreach (var html in messages)
        {
            html.Should().NotContain("<img src=x onerror=alert(1)>");
            html.Should().Contain("&lt;img");
            html.Should().NotContain("{{");
        }
    }
}
