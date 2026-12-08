export function getDayName(date: Date): string {
  const days = [
    "Dom",
    "Seg",
    "Ter",
    "Qua",
    "Qui",
    "Sex",
    "Sáb",
  ];

  return days[date.getDay()];
}

/**
 * Obtém os próximos dias úteis.
 *
 * Exclui sábados e domingos.
 * Ainda não considera feriados.
 */
export function getNextDays(count: number): Date[] {
  const result: Date[] = [];

  const today = new Date();
  today.setHours(0, 0, 0, 0);

  let offset = 1;

  while (result.length < count) {
    const date = new Date(today);

    date.setDate(
      today.getDate() + offset
    );

    offset++;

    const dayOfWeek = date.getDay();

    if (
      dayOfWeek !== 0 &&
      dayOfWeek !== 6
    ) {
      result.push(date);
    }
  }

  return result;
}

/**
 * Formata a data e a hora escolhidas
 * para a reunião com o consultor.
 */
export function formatVisitDate(
  date: Date,
  time: string
): string {
  return (
    `${getDayName(date)} ` +
    `${date.getDate()}/` +
    `${date.getMonth() + 1}/` +
    `${date.getFullYear()} às ${time}`
  );
}