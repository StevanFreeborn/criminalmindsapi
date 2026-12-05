import type { Character } from '../types';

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
