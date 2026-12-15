using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using Back.API.Services;

namespace Back.API.Hubs;

/// <summary>
/// Hub de tempo real de certificados. O coordenador entra no grupo do curso que
/// coordena e o servidor empurra o evento apenas para esse grupo.
///
/// A mensagem NÃO carrega dados sensíveis — apenas sinaliza que um novo
/// certificado chegou. O cliente, ao receber o sinal, exibe a notificação e
/// (ao abrir a validação) refaz o fetch autenticado via REST.
/// </summary>
[Authorize(Roles = "COORDENADOR")]
public class CertificadoHub(ResourceAuthorizationService access) : Hub
{
    public static string GrupoDoCurso(string cursoId) => $"curso-{cursoId}";

    public async Task EntrarCurso(string cursoId)
    {
        if (!Guid.TryParse(cursoId, out var id)) throw new HubException("Curso inválido.");
        await access.EnsureCourseAsync(Context.User!, id);
        await Groups.AddToGroupAsync(Context.ConnectionId, GrupoDoCurso(id.ToString()));
    }

    public async Task SairCurso(string cursoId)
    {
        if (!Guid.TryParse(cursoId, out var id)) throw new HubException("Curso inválido.");
        await access.EnsureCourseAsync(Context.User!, id);
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, GrupoDoCurso(id.ToString()));
    }
}
