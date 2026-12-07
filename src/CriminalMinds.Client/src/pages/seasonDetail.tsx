import { useEffect, useState } from 'react';
import { Container } from 'react-bootstrap';
import { Link, useParams } from 'react-router-dom';

import EpisodeTable from '../components/episodeTable';
import Loading from '../components/loading';
import LoadingError from '../components/loadingError';
import { getEpisodes } from '../services/episodeService';
import { getSeason } from '../services/seasonService';
import { formatDate } from '../formatters';
import type { Episode, Season } from '../types';

const failureMessage = 'Failed to load season.';

type SeasonDetailState =
  | { status: 'loading' }
  | { status: 'error' }
  | { status: 'ready'; season: Season; episodes: Episode[] };

export default function SeasonDetail() {
  const { number = '' } = useParams();
  const seasonNumber = Number(number);
  const [state, setState] = useState<SeasonDetailState>({ status: 'loading' });
  const [reloadKey, setReloadKey] = useState(0);

  useEffect(() => {
    void (async () => {
      setState({ status: 'loading' });

      try {
        const [season, episodes] = await Promise.all([
          getSeason(seasonNumber),
          getEpisodes(seasonNumber),
        ]);

        setState({ status: 'ready', season, episodes });
      } catch {
        setState({ status: 'error' });
      }
    })();
  }, [seasonNumber, reloadKey]);

  if (state.status === 'loading') {
    return <Loading />;
  }

  if (state.status === 'error') {
    return (
      <LoadingError
        message={failureMessage}
        handleClick={() => setReloadKey(key => key + 1)}
      />
    );
  }

  return (
    <Container className='py-4'>
      <Link
        to='/seasons'
        className='link-dark'
      >
        &larr; Back to seasons
      </Link>

      <h1 className='mt-3'>Season {state.season.seasonNumber}</h1>

      <p className='text-muted'>
        {state.season.numberOfEpisodes ?? 'Unknown'} episodes &middot;{' '}
        {formatDate(state.season.dateFirstAired)} &ndash; {formatDate(state.season.dateLastAired)}
      </p>

      <EpisodeTable episodes={state.episodes} />
    </Container>
  );
}
