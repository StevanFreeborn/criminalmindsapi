import { afterEach, describe, expect, it, vi } from 'vitest';

import { getEpisode, getEpisodes } from './episodeService';
import { createEpisode } from '../test/factories';

describe('episodeService', () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it('requests all episodes when no season is provided', async () => {
    const episodes = [createEpisode()];
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: () => Promise.resolve(episodes),
    });

    vi.stubGlobal('fetch', fetchMock);

    const result = await getEpisodes();

    expect(fetchMock).toHaveBeenCalledWith('/api/episodes', {
      headers: { 'x-api-version': '1' },
    });
    expect(result).toEqual(episodes);
  });

  it('requests episodes for a season', async () => {
    const episodes = [createEpisode()];
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: () => Promise.resolve(episodes),
    });

    vi.stubGlobal('fetch', fetchMock);

    await getEpisodes(1);

    expect(fetchMock).toHaveBeenCalledWith('/api/episodes?season=1', {
      headers: { 'x-api-version': '1' },
    });
  });

  it('requests an episode by number in series', async () => {
    const episode = createEpisode();
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: () => Promise.resolve(episode),
    });

    vi.stubGlobal('fetch', fetchMock);

    const result = await getEpisode(1);

    expect(fetchMock).toHaveBeenCalledWith('/api/episodes/1', {
      headers: { 'x-api-version': '1' },
    });
    expect(result).toEqual(episode);
  });

  it('throws when the episode list request fails', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: false,
        status: 500,
      }),
    );

    await expect(getEpisodes(1)).rejects.toThrow('Failed to load episodes: 500');
  });

  it('throws when the episode detail request fails', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: false,
        status: 404,
      }),
    );

    await expect(getEpisode(999)).rejects.toThrow('Failed to load episode: 404');
  });
});
