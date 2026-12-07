import type { Season } from '../types';
import { versionHeader, versionHeaderValue } from '../constants';

const SEASONS_ENDPOINT = '/api/seasons';

export async function getSeasons(signal?: AbortSignal): Promise<Season[]> {
  const options: RequestInit = {
    headers: {
      [versionHeader]: versionHeaderValue,
    },
  };

  if (signal) {
    options.signal = signal;
  }

  const response = await fetch(SEASONS_ENDPOINT, options);

  if (!response.ok) {
    throw new Error(`Failed to load seasons: ${response.status}`);
  }

  return (await response.json()) as Season[];
}

export async function getSeason(seasonNumber: number): Promise<Season> {
  const response = await fetch(`${SEASONS_ENDPOINT}/${seasonNumber}`, {
    headers: {
      [versionHeader]: versionHeaderValue,
    },
  });

  if (!response.ok) {
    throw new Error(`Failed to load season: ${response.status}`);
  }

  return (await response.json()) as Season;
}
