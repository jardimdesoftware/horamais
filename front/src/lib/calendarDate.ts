/** Datas acadêmicas representam dias do calendário, sem conversão de fuso. */
export function formatCalendarDate(value: string | null | undefined): string {
  const match = value?.match(/^(\d{4})-(\d{2})-(\d{2})(?:$|T)/);
  if (!match) return 'Data indisponível';
  const [, year, month, day] = match;
  const date = new Date(`${year}-${month}-${day}T00:00:00Z`);
  if (
    Number.isNaN(date.getTime()) ||
    date.toISOString().slice(0, 10) !== `${year}-${month}-${day}`
  ) {
    return 'Data indisponível';
  }
  return `${day}/${month}/${year}`;
}

export function formatCalendarDateRange(start: string, end: string): string {
  const first = formatCalendarDate(start);
  const last = formatCalendarDate(end);
  return first === last ? first : `${first} a ${last}`;
}
