import { afterEach, describe, expect, it, vi } from 'vitest';

import { getCharacters, getCharacter } from './characterService';
import { createCharacter } from '../test/factories';

describe('characterService', () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it('requests all characters when no filters are provided', async () => {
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

  it('requests characters with search filters', async () => {
    const characters = [createCharacter()];
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: () => Promise.resolve(characters),
    });

    vi.stubGlobal('fetch', fetchMock);

    await getCharacters({
      name: 'Gideon',
      actorName: 'Mandy',
      season: 1,
    });

    expect(fetchMock).toHaveBeenCalledWith('/api/characters?name=Gideon&actorName=Mandy&season=1', {
      headers: { 'x-api-version': '1' },
    });
  });

  it('requests a character by id', async () => {
    const character = createCharacter();
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: () => Promise.resolve(character),
    });

    vi.stubGlobal('fetch', fetchMock);

    const result = await getCharacter(character.id);

    expect(fetchMock).toHaveBeenCalledWith(`/api/characters/${character.id}`, {
      headers: { 'x-api-version': '1' },
    });
    expect(result).toEqual(character);
  });

  it('passes an abort signal to the request', async () => {
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: () => Promise.resolve([]),
    });
    const controller = new AbortController();

    vi.stubGlobal('fetch', fetchMock);

    await getCharacters({}, controller.signal);

    expect(fetchMock).toHaveBeenCalledWith('/api/characters', {
      headers: { 'x-api-version': '1' },
      signal: controller.signal,
    });
  });

  it('throws when the character list request fails', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: false,
        status: 503,
      }),
    );

    await expect(getCharacters()).rejects.toThrow('Failed to load characters: 503');
  });

  it('throws when the character detail request fails', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: false,
        status: 404,
      }),
    );

    await expect(getCharacter('missing')).rejects.toThrow('Failed to load character: 404');
  });
});
