import { afterEach, describe, expect, it, vi } from 'vitest';

import { getSeason, getSeasons } from './seasonService';
import { createSeason } from '../test/factories';

describe('seasonService', () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it('requests all seasons', async () => {
    const seasons = [createSeason()];
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: () => Promise.resolve(seasons),
    });

    vi.stubGlobal('fetch', fetchMock);

    const result = await getSeasons();

    expect(fetchMock).toHaveBeenCalledWith('/api/seasons', {
      headers: { 'x-api-version': '1' },
    });
    expect(result).toEqual(seasons);
  });

  it('passes an abort signal when requesting all seasons', async () => {
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: () => Promise.resolve([]),
    });
    const controller = new AbortController();

    vi.stubGlobal('fetch', fetchMock);

    await getSeasons(controller.signal);

    expect(fetchMock).toHaveBeenCalledWith('/api/seasons', {
      headers: { 'x-api-version': '1' },
      signal: controller.signal,
    });
  });

  it('requests a season by number', async () => {
    const season = createSeason();
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: () => Promise.resolve(season),
    });

    vi.stubGlobal('fetch', fetchMock);

    const result = await getSeason(season.seasonNumber);

    expect(fetchMock).toHaveBeenCalledWith(`/api/seasons/${season.seasonNumber}`, {
      headers: { 'x-api-version': '1' },
    });
    expect(result).toEqual(season);
  });

  it('throws when the season list request fails', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: false,
        status: 500,
      }),
    );

    await expect(getSeasons()).rejects.toThrow('Failed to load seasons: 500');
  });

  it('throws when the season detail request fails', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: false,
        status: 404,
      }),
    );

    await expect(getSeason(99)).rejects.toThrow('Failed to load season: 404');
  });
});
