using System;

namespace Back.Application.Common;

public static class CalendarDate
{
    // Datas de certificados representam um dia do calendário, não um instante.
    // A marca UTC atende ao timestamptz sem converter o dia pelo fuso do servidor.
    public static DateTime AsUtc(DateTime value) => DateTime.SpecifyKind(value.Date, DateTimeKind.Utc);
}
