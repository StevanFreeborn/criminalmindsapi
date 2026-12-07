import { useEffect, useState } from 'react';
import { Col, Container, Row } from 'react-bootstrap';
import { Link, useParams } from 'react-router-dom';

import CharacterImage from '../components/characterImage';
import Loading from '../components/loading';
import LoadingError from '../components/loadingError';
import { getCharacter } from '../services/characterService';
import type { Character } from '../types';

const failureMessage = 'Failed to load character.';

type CharacterState =
  { status: 'loading' } | { status: 'error' } | { status: 'ready'; character: Character };

export default function CharacterDetail() {
  const { id = '' } = useParams();
  const [state, setState] = useState<CharacterState>({ status: 'loading' });
  const [reloadKey, setReloadKey] = useState(0);

  useEffect(() => {
    void (async () => {
      setState({ status: 'loading' });

      try {
        const character = await getCharacter(id);

        setState({ status: 'ready', character });
      } catch {
        setState({ status: 'error' });
      }
    })();
  }, [id, reloadKey]);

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

  const { character } = state;

  return (
    <Container className='py-4'>
      <Link
        to='/'
        className='link-dark'
      >
        &larr; Back to characters
      </Link>

      <Row className='mt-3 g-4'>
        <Col md={4}>
          <CharacterImage
            image={character.image}
            name={character.fullName}
            className='character-detail-picture'
            imageClassName='character-card-image'
          />
        </Col>

        <Col md={8}>
          <h1>{character.fullName}</h1>

          <p className='text-muted'>Portrayed by {character.actorFullName}</p>

          <p>{character.bio ?? 'No biography available.'}</p>

          <h2 className='h5 mt-4'>Seasons</h2>

          <div className='mb-4'>
            {character.seasons.map(season => (
              <Link
                to={`/seasons/${season}`}
                className='badge bg-secondary text-decoration-none me-2 mb-2'
                key={season}
              >
                Season {season}
              </Link>
            ))}
          </div>

          <dl className='row'>
            <dt className='col-sm-3'>First episode</dt>
            <dd className='col-sm-9'>{character.firstEpisode}</dd>

            <dt className='col-sm-3'>Last episode</dt>
            <dd className='col-sm-9'>{character.lastEpisode}</dd>
          </dl>
        </Col>
      </Row>
    </Container>
  );
}
