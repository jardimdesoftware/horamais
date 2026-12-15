using Back.Application.Interfaces.Identity;
using Google.Apis.Auth;
using System.Threading.Tasks;

namespace Back.Infrastructure.Services;

public sealed class GoogleIdTokenValidator : IGoogleIdTokenValidator
{
    public async Task<VerifiedGoogleIdentity> ValidateAsync(string idToken, string clientId)
    {
        var payload = await GoogleJsonWebSignature.ValidateAsync(idToken,
            new GoogleJsonWebSignature.ValidationSettings { Audience = new[] { clientId } });
        return new(payload.Email ?? "", payload.Name ?? payload.Email ?? "", payload.EmailVerified);
    }
}
