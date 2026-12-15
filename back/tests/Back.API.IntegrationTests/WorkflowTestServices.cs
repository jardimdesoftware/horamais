using System.Collections.Concurrent;
using Back.Application.Interfaces;
using Back.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Back.Application.Interfaces.Identity;
using Google.Apis.Auth;

namespace Back.API.IntegrationTests;

// Somente as fronteiras externas são substituídas. HTTP, JWT, Identity,
// autorização, casos de uso, templates, EF e PostgreSQL continuam reais.
public sealed class TestFileStorage : IFileStorageService
{
    private readonly ConcurrentDictionary<string, (byte[] Bytes, string ContentType)> files = new();

    public async Task<string> UploadAsync(IFormFile file, string objectKey)
    {
        using var buffer = new MemoryStream();
        await file.CopyToAsync(buffer);
        files[objectKey] = (buffer.ToArray(), file.ContentType);
        return objectKey;
    }

    public Task<(Stream Content, string ContentType)> DownloadAsync(string objectKey)
    {
        if (!files.TryGetValue(objectKey, out var file))
            throw new KeyNotFoundException("Anexo de teste não encontrado.");
        return Task.FromResult<(Stream, string)>((new MemoryStream(file.Bytes, writable: false), file.ContentType));
    }

    public Task DeleteAsync(string objectKey)
    {
        files.TryRemove(objectKey, out _);
        return Task.CompletedTask;
    }
}

public sealed class RecordingEmailService : IEmailService
{
    public record Message(string Recipient, string Subject, string Html);
    public ConcurrentQueue<Message> Messages { get; } = new();

    public Task EnviarEmailAsync(string destinatario, string assunto, string corpoHtml)
    {
        Messages.Enqueue(new(destinatario, assunto, corpoHtml));
        return Task.CompletedTask;
    }
}

// A assinatura externa do Google é a única fronteira OAuth substituída.
// Tickets de cadastro, JWTs da aplicação e a autorização continuam reais.
public sealed class TestGoogleIdTokenValidator : IGoogleIdTokenValidator
{
    private readonly ConcurrentDictionary<string, VerifiedGoogleIdentity> identities = new();

    public string Issue(string email, string name = "Conta sintética", bool verified = true)
    {
        var token = Guid.NewGuid().ToString("N");
        identities[token] = new(email, name, verified);
        return token;
    }

    public Task<VerifiedGoogleIdentity> ValidateAsync(string idToken, string clientId)
    {
        if (clientId != "teste-client-id.apps.googleusercontent.com" || !identities.TryGetValue(idToken, out var identity))
            throw new InvalidJwtException("Identidade externa de teste inválida.");
        return Task.FromResult(identity);
    }
}
