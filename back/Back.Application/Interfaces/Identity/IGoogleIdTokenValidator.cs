using System.Threading.Tasks;

namespace Back.Application.Interfaces.Identity;

public record VerifiedGoogleIdentity(string Email, string Name, bool EmailVerified);

public interface IGoogleIdTokenValidator
{
    Task<VerifiedGoogleIdentity> ValidateAsync(string idToken, string clientId);
}
