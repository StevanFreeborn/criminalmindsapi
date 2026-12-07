import { useEffect, useState } from 'react';
import { Button, Col, Container, Form, Row } from 'react-bootstrap';
import { useSearchParams } from 'react-router-dom';

import CardHolder from '../components/cardHolder';
import CharacterCard from '../components/characterCard';
import EmptyState from '../components/emptyState';
import Greeting from '../components/greeting';
import Loading from '../components/loading';
import LoadingError from '../components/loadingError';
import { getCharacters } from '../services/characterService';
import { getSeasons } from '../services/seasonService';
import type { Character, Season } from '../types';

const failureMessage = 'Failed to load characters.';

export const FILTER_DEBOUNCE_MS = 300;

type HomeState = {
  status: 'loading' | 'ready' | 'error';
  characters: Character[];
  isRefreshing: boolean;
};

const initialState: HomeState = {
  status: 'loading',
  characters: [],
  isRefreshing: false,
};

function parseSeason(value: string): number | undefined {
  if (!value) {
    return undefined;
  }

  return Number(value);
}

export default function Home() {
  const [searchParams, setSearchParams] = useSearchParams();
  const [state, setState] = useState<HomeState>(initialState);
  const [seasons, setSeasons] = useState<Season[]>([]);
  const [reloadKey, setReloadKey] = useState(0);

  const name = searchParams.get('name') ?? '';
  const actorName = searchParams.get('actorName') ?? '';
  const seasonValue = searchParams.get('season') ?? '';
  const season = parseSeason(seasonValue);

  useEffect(() => {
    const controller = new AbortController();

    void getSeasons(controller.signal)
      .then(setSeasons)
      .catch(() => undefined);

    return () => controller.abort();
  }, []);

  useEffect(() => {
    const controller = new AbortController();

    const timeout = window.setTimeout(() => {
      setState(previous => {
        if (previous.status === 'loading') {
          return previous;
        }

        if (previous.status === 'error' && previous.characters.length === 0) {
          return initialState;
        }

        return {
          status: 'ready',
          characters: previous.characters,
          isRefreshing: true,
        };
      });

      void (async () => {
        try {
          const characters = await getCharacters({ name, actorName, season }, controller.signal);

          if (controller.signal.aborted) {
            return;
          }

          setState({ status: 'ready', characters, isRefreshing: false });
        } catch {
          if (controller.signal.aborted) {
            return;
          }

          setState(previous => ({
            status: 'error',
            characters: previous.characters,
            isRefreshing: false,
          }));
        }
      })();
    }, FILTER_DEBOUNCE_MS);

    return () => {
      window.clearTimeout(timeout);
      controller.abort();
    };
  }, [name, actorName, season, reloadKey]);

  const updateFilter = (key: string, value: string) => {
    const next = new URLSearchParams(searchParams);

    if (value) {
      next.set(key, value);
    } else {
      next.delete(key);
    }

    setSearchParams(next, { replace: true });
  };

  const clearFilters = () => {
    setSearchParams(new URLSearchParams(), { replace: true });
  };

  const retry = () => {
    setReloadKey(key => key + 1);
  };

  return (
    <>
      <Greeting />

      <Container className='pb-4'>
        <Row className='g-3 align-items-end'>
          <Col
            xs={12}
            sm={6}
            lg={3}
          >
            <Form.Group controlId='character-name'>
              <Form.Label>Character name</Form.Label>
              <Form.Control
                value={name}
                onChange={event => updateFilter('name', event.target.value)}
                placeholder='Search by character'
              />
            </Form.Group>
          </Col>

          <Col
            xs={12}
            sm={6}
            lg={3}
          >
            <Form.Group controlId='actor-name'>
              <Form.Label>Actor name</Form.Label>
              <Form.Control
                value={actorName}
                onChange={event => updateFilter('actorName', event.target.value)}
                placeholder='Search by actor'
              />
            </Form.Group>
          </Col>

          <Col
            xs={12}
            sm={6}
            lg={3}
          >
            <Form.Group controlId='character-season'>
              <Form.Label>Season</Form.Label>
              <Form.Select
                value={seasonValue}
                onChange={event => updateFilter('season', event.target.value)}
              >
                <option value=''>All seasons</option>
                {seasons.map(seasonOption => (
                  <option
                    key={seasonOption.id}
                    value={seasonOption.seasonNumber}
                  >
                    Season {seasonOption.seasonNumber}
                  </option>
                ))}
              </Form.Select>
            </Form.Group>
          </Col>

          <Col
            xs={12}
            sm={6}
            lg={3}
          >
            <Button
              variant='outline-secondary'
              className='w-100'
              onClick={clearFilters}
            >
              Clear
            </Button>
          </Col>
        </Row>
      </Container>

      {state.status === 'loading' ? (
        <Loading />
      ) : state.status === 'error' && state.characters.length === 0 ? (
        <LoadingError
          message={failureMessage}
          handleClick={retry}
        />
      ) : (
        <>
          {state.status === 'error' && (
            <div
              role='alert'
              className='text-center py-2'
            >
              <span className='text-danger'>{failureMessage}</span>{' '}
              <Button
                variant='link'
                size='sm'
                className='p-0 align-baseline'
                onClick={retry}
              >
                Try again
              </Button>
            </div>
          )}

          <div
            className='position-relative'
            aria-busy={state.isRefreshing}
          >
            {state.isRefreshing && (
              <div
                role='status'
                aria-label='Updating results'
                aria-live='polite'
                className='position-absolute top-0 end-0 m-3 d-flex align-items-center justify-content-center p-2 bg-light rounded-circle shadow-sm'
              >
                <span
                  className='spinner-border spinner-border-sm'
                  aria-hidden='true'
                />
              </div>
            )}

            {state.characters.length === 0 ? (
              <EmptyState message='No characters match those filters.' />
            ) : (
              <CardHolder>
                {state.characters.map(character => (
                  <CharacterCard
                    character={character}
                    key={character.id}
                  />
                ))}
              </CardHolder>
            )}
          </div>
        </>
      )}
    </>
  );
}
