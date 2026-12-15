using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;
using Back.API.Services;

namespace Back.API.Hubs;

/// <summary>
/// Hub de tempo real da turma. O cliente entra no grupo da turma que está
/// visualizando e o servidor empurra eventos apenas para esse grupo.
///
/// A mensagem NÃO carrega dados sensíveis — apenas sinaliza que a lista de alunos
/// mudou. O cliente, ao receber o sinal, refaz o fetch autenticado via REST.
/// </summary>
[Authorize(Roles = "COORDENADOR")]
public class TurmaHub(ResourceAuthorizationService access) : Hub
{
    public static string GrupoDaTurma(string turmaId) => $"turma-{turmaId}";

    public async Task EntrarTurma(string turmaId)
    {
        if (!Guid.TryParse(turmaId, out var id)) throw new HubException("Turma inválida.");
        await access.EnsureTurmaAsync(Context.User!, id.ToString());
        await Groups.AddToGroupAsync(Context.ConnectionId, GrupoDaTurma(id.ToString()));
    }

    public async Task SairTurma(string turmaId)
    {
        if (!Guid.TryParse(turmaId, out var id)) throw new HubException("Turma inválida.");
        await access.EnsureTurmaAsync(Context.User!, id.ToString());
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, GrupoDaTurma(id.ToString()));
    }
}
