import type { Episode } from '../types';
import { versionHeader, versionHeaderValue } from '../constants';

const EPISODES_ENDPOINT = '/api/episodes';

export async function getEpisodes(season?: number): Promise<Episode[]> {
  const query = season === undefined ? '' : `?season=${season}`;
  const response = await fetch(`${EPISODES_ENDPOINT}${query}`, {
    headers: {
      [versionHeader]: versionHeaderValue,
    },
  });

  if (!response.ok) {
    throw new Error(`Failed to load episodes: ${response.status}`);
  }

  return (await response.json()) as Episode[];
}

export async function getEpisode(numberInSeries: number): Promise<Episode> {
  const response = await fetch(`${EPISODES_ENDPOINT}/${numberInSeries}`, {
    headers: {
      [versionHeader]: versionHeaderValue,
    },
  });

  if (!response.ok) {
    throw new Error(`Failed to load episode: ${response.status}`);
  }

  return (await response.json()) as Episode;
}
