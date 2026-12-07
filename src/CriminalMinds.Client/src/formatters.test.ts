import { describe, expect, it } from 'vitest';

import { formatDate, formatViewers } from './formatters';

describe('formatters', () => {
  it('formats a date', () => {
    expect(formatDate('2005-09-22T00:00:00')).toBe('Sep 22, 2005');
  });

  it('handles a missing date', () => {
    expect(formatDate(null)).toBe('Unknown');
  });

  it('formats a viewer count', () => {
    expect(formatViewers(19.57)).toBe('19.57M');
  });

  it('handles a missing viewer count', () => {
    expect(formatViewers(null)).toBe('Unknown');
  });
});
