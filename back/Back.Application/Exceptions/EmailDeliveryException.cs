using System;

namespace Back.Application.Exceptions;

/// <summary>Falha de transporte SMTP; não representa erro de configuração ou de programação.</summary>
public sealed class EmailDeliveryException(Exception innerException)
    : Exception("Não foi possível entregar o e-mail pelo servidor SMTP.", innerException)
{
}
