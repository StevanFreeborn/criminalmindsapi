import { afterEach, describe, expect, it, vi } from 'vitest';

import { getCharacters } from './characterService';
import { createCharacter } from '../test/factories';

describe('characterService', () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it('requests characters with the api version header', async () => {
    const characters = [createCharacter()];
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: () => Promise.resolve(characters),
    });

    vi.stubGlobal('fetch', fetchMock);

    const result = await getCharacters();

    expect(fetchMock).toHaveBeenCalledWith('/api/characters', {
      headers: { 'x-api-version': '1' },
    });
    expect(result).toEqual(characters);
  });

  it('throws when the request fails', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: false,
        status: 503,
      }),
    );

    await expect(getCharacters()).rejects.toThrow('Failed to load characters: 503');
  });
});
