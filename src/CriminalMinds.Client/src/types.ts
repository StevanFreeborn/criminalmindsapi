export interface Character {
  id: string;
  fullName: string;
  firstName: string | null;
  lastName: string | null;
  actorFullName: string;
  actorFirstName: string | null;
  actorLastName: string | null;
  seasons: number[];
  firstEpisode: string | null;
  lastEpisode: string | null;
  image: string | null;
  bio: string | null;
}

export interface AboutSectionContent {
  header: string;
  description: string;
}
