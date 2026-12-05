import { describe, expect, it } from 'vitest';

import { aboutSections, versionHeader, versionHeaderValue } from './constants';

describe('constants', () => {
  it('exposes the api version header', () => {
    expect(versionHeader).toBe('x-api-version');
    expect(versionHeaderValue).toBe('1');
  });

  it('describes the project in the about sections', () => {
    expect(aboutSections).toHaveLength(6);
    expect(aboutSections.map((section) => section.header)).toEqual([
      'Who',
      'What',
      'Why',
      'Issues',
      'Contact',
      'License',
    ]);

    for (const section of aboutSections) {
      expect(section.description.length).toBeGreaterThan(0);
    }
  });

  it('references the current technology stack', () => {
    const what = aboutSections.find((section) => section.header === 'What');
    const why = aboutSections.find((section) => section.header === 'Why');

    expect(what?.description).toContain('Scalar');
    expect(why?.description).toContain('SQLite');
    expect(why?.description).toContain('.NET 11');
  });
});
