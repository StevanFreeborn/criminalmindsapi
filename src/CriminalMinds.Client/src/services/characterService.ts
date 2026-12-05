import type { Character } from '../types';
import { versionHeader, versionHeaderValue } from '../constants';

const CHARACTERS_ENDPOINT = '/api/characters';

export async function getCharacters(): Promise<Character[]> {
  const response = await fetch(CHARACTERS_ENDPOINT, {
    headers: {
      [versionHeader]: versionHeaderValue,
    },
  });

  if (!response.ok) {
    throw new Error(`Failed to load characters: ${response.status}`);
  }

  return (await response.json()) as Character[];
}
