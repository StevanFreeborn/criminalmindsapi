export type Season = {
  id: string;
  seasonNumber: number;
  numberOfEpisodes: number | null;
  dateFirstAired: string | null;
  dateLastAired: string | null;
};

export type Episode = {
  id: string;
  season: number | null;
  numberInSeries: number | null;
  numberInSeason: number | null;
  title: string | null;
  summary: string | null;
  directedBy: string | null;
  writtenBy: string[];
  airDate: string | null;
  usViewersInMillions: number | null;
};

export type Character = {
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
};

export type AboutSectionContent = {
  header: string;
  description: string;
};
