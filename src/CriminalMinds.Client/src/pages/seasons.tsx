import { useEffect, useState } from 'react';
import { Col, Container, Row } from 'react-bootstrap';

import EmptyState from '../components/emptyState';
import Loading from '../components/loading';
import LoadingError from '../components/loadingError';
import SeasonCard from '../components/seasonCard';
import { getSeasons } from '../services/seasonService';
import type { Season } from '../types';

const failureMessage = 'Failed to load seasons.';

type SeasonsState =
  { status: 'loading' } | { status: 'error' } | { status: 'ready'; seasons: Season[] };

export default function Seasons() {
  const [state, setState] = useState<SeasonsState>({ status: 'loading' });
  const [reloadKey, setReloadKey] = useState(0);

  useEffect(() => {
    void (async () => {
      setState({ status: 'loading' });

      try {
        const seasons = await getSeasons();

        setState({ status: 'ready', seasons });
      } catch {
        setState({ status: 'error' });
      }
    })();
  }, [reloadKey]);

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
    <Container
      fluid
      className='py-4'
    >
      <h1 className='mb-3'>Seasons</h1>

      {state.seasons.length === 0 ? (
        <EmptyState message='No seasons found.' />
      ) : (
        <Row
          xs={1}
          sm={2}
          md={3}
          lg={4}
          xl={5}
          className='g-3'
        >
          {state.seasons.map(season => (
            <Col key={season.id}>
              <SeasonCard season={season} />
            </Col>
          ))}
        </Row>
      )}
    </Container>
  );
}
