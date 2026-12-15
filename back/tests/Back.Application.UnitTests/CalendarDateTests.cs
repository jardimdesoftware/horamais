using System;
using Back.Application.Common;
using FluentAssertions;

namespace Back.Application.UnitTests;

public class CalendarDateTests
{
    [Theory]
    [InlineData(DateTimeKind.Unspecified)]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Utc)]
    public void Preserva_Dia_Do_Calendario_Sem_Conversao_De_Fuso(DateTimeKind kind)
    {
        var input = new DateTime(2026, 12, 14, 23, 30, 0, kind);
        var result = CalendarDate.AsUtc(input);
        result.Should().Be(new DateTime(2026, 12, 14, 0, 0, 0, DateTimeKind.Utc));
        result.Kind.Should().Be(DateTimeKind.Utc);
    }
}
