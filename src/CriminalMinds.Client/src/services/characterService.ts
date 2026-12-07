import type { Character } from '../types';
import { versionHeader, versionHeaderValue } from '../constants';

const CHARACTERS_ENDPOINT = '/api/characters';

export type CharacterFilters = {
  name?: string;
  actorName?: string;
  season?: number;
};

function buildCharacterQuery(filters: CharacterFilters): string {
  const params = new URLSearchParams();

  if (filters.name) {
    params.set('name', filters.name);
  }

  if (filters.actorName) {
    params.set('actorName', filters.actorName);
  }

  if (filters.season !== undefined) {
    params.set('season', String(filters.season));
  }

  const query = params.toString();

  return query ? `?${query}` : '';
}

export async function getCharacters(
  filters: CharacterFilters = {},
  signal?: AbortSignal,
): Promise<Character[]> {
  const options: RequestInit = {
    headers: {
      [versionHeader]: versionHeaderValue,
    },
  };

  if (signal) {
    options.signal = signal;
  }

  const response = await fetch(`${CHARACTERS_ENDPOINT}${buildCharacterQuery(filters)}`, options);

  if (!response.ok) {
    throw new Error(`Failed to load characters: ${response.status}`);
  }

  return (await response.json()) as Character[];
}

export async function getCharacter(id: string): Promise<Character> {
  const response = await fetch(`${CHARACTERS_ENDPOINT}/${id}`, {
    headers: {
      [versionHeader]: versionHeaderValue,
    },
  });

  if (!response.ok) {
    throw new Error(`Failed to load character: ${response.status}`);
  }

  return (await response.json()) as Character;
}
