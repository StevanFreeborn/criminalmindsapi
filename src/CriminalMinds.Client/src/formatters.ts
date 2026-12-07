export function formatDate(value: string | null): string {
  if (!value) {
    return 'Unknown';
  }

  return new Date(value).toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
  });
}

export function formatViewers(value: number | null): string {
  if (value === null) {
    return 'Unknown';
  }

  return `${value.toFixed(2)}M`;
}
