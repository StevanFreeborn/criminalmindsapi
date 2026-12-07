import { useEffect, useState } from 'react';
import { Container } from 'react-bootstrap';
import { Link, useParams } from 'react-router-dom';

import Loading from '../components/loading';
import LoadingError from '../components/loadingError';
import { formatDate, formatViewers } from '../formatters';
import { getEpisode } from '../services/episodeService';
import type { Episode } from '../types';

const failureMessage = 'Failed to load episode.';

type EpisodeState =
  { status: 'loading' } | { status: 'error' } | { status: 'ready'; episode: Episode };

export default function EpisodeDetail() {
  const { number = '' } = useParams();
  const episodeNumber = Number(number);
  const [state, setState] = useState<EpisodeState>({ status: 'loading' });
  const [reloadKey, setReloadKey] = useState(0);

  useEffect(() => {
    void (async () => {
      setState({ status: 'loading' });

      try {
        const episode = await getEpisode(episodeNumber);

        setState({ status: 'ready', episode });
      } catch {
        setState({ status: 'error' });
      }
    })();
  }, [episodeNumber, reloadKey]);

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

  const { episode } = state;

  return (
    <Container className='py-4'>
      <Link
        to={`/seasons/${episode.season}`}
        className='link-dark'
      >
        &larr; Back to season
      </Link>

      <h1 className='mt-3'>{episode.title}</h1>

      <p className='text-muted'>
        Season {episode.season} &middot; Episode {episode.numberInSeason} &middot;{' '}
        {formatDate(episode.airDate)}
      </p>

      <p>{episode.summary ?? 'No summary available.'}</p>

      <dl className='row'>
        <dt className='col-sm-3'>Directed by</dt>
        <dd className='col-sm-9'>{episode.directedBy}</dd>

        <dt className='col-sm-3'>Written by</dt>
        <dd className='col-sm-9'>{episode.writtenBy.join(', ')}</dd>

        <dt className='col-sm-3'>U.S. viewers</dt>
        <dd className='col-sm-9'>{formatViewers(episode.usViewersInMillions)}</dd>
      </dl>
    </Container>
  );
}
