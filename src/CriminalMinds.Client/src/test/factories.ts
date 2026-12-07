import type { Character, Episode, Season } from '../types';

export function createCharacter(overrides: Partial<Character> = {}): Character {
  return {
    id: '5032c56e-ec48-5830-ba22-e1989d98ac64',
    fullName: 'Jason Gideon',
    firstName: 'Jason',
    lastName: 'Gideon',
    actorFullName: 'Mandy Patinkin',
    actorFirstName: 'Mandy',
    actorLastName: 'Patinkin',
    seasons: [1, 2, 3],
    firstEpisode: 'Extreme Aggressor',
    lastEpisode: 'In Name and Blood',
    image: '/characters/jason-gideon.png',
    bio: 'Jason Gideon was a criminal profiler.',
    ...overrides,
  };
}

export function createSeason(overrides: Partial<Season> = {}): Season {
  return {
    id: 'd7a1f1e6-2689-5b1f-9d62-3c4f8a40e111',
    seasonNumber: 1,
    numberOfEpisodes: 22,
    dateFirstAired: '2005-09-22T00:00:00',
    dateLastAired: '2006-05-10T00:00:00',
    ...overrides,
  };
}

export function createEpisode(overrides: Partial<Episode> = {}): Episode {
  return {
    id: '32f7c2c1-4ff2-5f5f-9f6a-7c1a1f3e9a11',
    season: 1,
    numberInSeries: 1,
    numberInSeason: 1,
    title: 'Extreme Aggressor',
    summary:
      'When a Seattle woman goes missing, the BAU sets out to apprehend the killer and rescue his latest victim.',
    directedBy: 'Richard Shepard',
    writtenBy: ['Jeff Davis'],
    airDate: '2005-09-22T00:00:00',
    usViewersInMillions: 19.57,
    ...overrides,
  };
}
