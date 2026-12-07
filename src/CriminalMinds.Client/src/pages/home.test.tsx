import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { afterEach, describe, expect, it, vi } from 'vitest';

import Home from './home';
import { createCharacter, createSeason } from '../test/factories';

const headers = { 'x-api-version': '1' };
const requestOptions = {
  headers,
  signal: expect.any(AbortSignal) as AbortSignal,
};

function renderHome(route = '/') {
  return render(
    <MemoryRouter initialEntries={[route]}>
      <Home />
    </MemoryRouter>,
  );
}

function ok(data: unknown) {
  return {
    ok: true,
    json: () => Promise.resolve(data),
  };
}

type ResponseLike = {
  ok: boolean;
  status?: number;
  json: () => Promise<unknown>;
};

type ResponseFactory = () => Promise<ResponseLike>;

function stubApi({
  characters = () => Promise.resolve(ok([createCharacter()])),
  seasons = () => Promise.resolve(ok([createSeason()])),
}: { characters?: ResponseFactory; seasons?: ResponseFactory } = {}) {
  const fetchMock = vi
    .fn()
    .mockImplementation((url: string) => (url === '/api/seasons' ? seasons() : characters()));

  vi.stubGlobal('fetch', fetchMock);

  return fetchMock;
}

function countCharacterRequests(fetchMock: ReturnType<typeof vi.fn>) {
  return fetchMock.mock.calls.filter(call => String(call[0]).startsWith('/api/characters')).length;
}

function deferred<T>() {
  let resolve!: (value: T) => void;
  let reject!: (reason?: unknown) => void;
  const promise = new Promise<T>((resolvePromise, rejectPromise) => {
    resolve = resolvePromise;
    reject = rejectPromise;
  });

  return { promise, resolve, reject };
}

describe('Home', () => {
  afterEach(() => {
    vi.unstubAllGlobals();
    vi.useRealTimers();
  });

  it('shows a loading state while characters are requested', () => {
    vi.stubGlobal('fetch', vi.fn().mockReturnValue(new Promise(() => undefined)));

    renderHome();

    expect(screen.getByRole('status', { name: 'Loading' })).toBeInTheDocument();
  });

  it('renders character cards once characters are loaded', async () => {
    const fetchMock = stubApi();

    renderHome();

    expect(await screen.findByText('Jason Gideon')).toBeInTheDocument();
    expect(fetchMock).toHaveBeenCalledWith('/api/characters', requestOptions);
  });

  it('keeps the current roster visible while a filter request is in flight', async () => {
    const refresh = deferred<ResponseLike>();
    let characterAttempts = 0;

    stubApi({
      characters: () => {
        characterAttempts += 1;

        return characterAttempts === 1 ? Promise.resolve(ok([createCharacter()])) : refresh.promise;
      },
    });

    renderHome();

    expect(await screen.findByText('Jason Gideon')).toBeInTheDocument();

    await userEvent.type(screen.getByLabelText('Character name'), 'G');

    expect(await screen.findByRole('status', { name: 'Updating results' })).toBeInTheDocument();
    expect(screen.getByText('Jason Gideon')).toBeInTheDocument();
    expect(screen.queryByRole('status', { name: 'Loading' })).not.toBeInTheDocument();

    refresh.resolve(ok([createCharacter({ fullName: 'Spencer Reid' })]));

    expect(await screen.findByText('Spencer Reid')).toBeInTheDocument();
    await waitFor(() => expect(screen.queryByText('Jason Gideon')).not.toBeInTheDocument());
    expect(screen.queryByRole('status', { name: 'Updating results' })).not.toBeInTheDocument();
  });

  it('keeps the empty state visible while a filter request is in flight', async () => {
    const refresh = deferred<ResponseLike>();
    let characterAttempts = 0;

    stubApi({
      characters: () => {
        characterAttempts += 1;

        return characterAttempts === 1 ? Promise.resolve(ok([])) : refresh.promise;
      },
    });

    renderHome();

    expect(await screen.findByText('No characters match those filters.')).toBeInTheDocument();

    await userEvent.type(screen.getByLabelText('Character name'), 'G');

    expect(await screen.findByRole('status', { name: 'Updating results' })).toBeInTheDocument();
    expect(screen.getByText('No characters match those filters.')).toBeInTheDocument();
    expect(screen.queryByRole('status', { name: 'Loading' })).not.toBeInTheDocument();

    refresh.resolve(ok([createCharacter()]));

    expect(await screen.findByText('Jason Gideon')).toBeInTheDocument();
  });

  it('keeps the current roster and shows an inline error when a refresh fails', async () => {
    let characterAttempts = 0;

    stubApi({
      characters: () => {
        characterAttempts += 1;

        if (characterAttempts === 1) {
          return Promise.resolve(ok([createCharacter()]));
        }

        if (characterAttempts === 2) {
          return Promise.reject(new Error('offline'));
        }

        return Promise.resolve(ok([createCharacter({ fullName: 'Spencer Reid' })]));
      },
    });

    renderHome();

    expect(await screen.findByText('Jason Gideon')).toBeInTheDocument();

    await userEvent.type(screen.getByLabelText('Character name'), 'G');

    expect(await screen.findByRole('alert')).toHaveTextContent('Failed to load characters.');
    expect(screen.getByText('Jason Gideon')).toBeInTheDocument();
    expect(screen.queryByRole('status', { name: 'Loading' })).not.toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: 'Try again' }));

    expect(await screen.findByText('Spencer Reid')).toBeInTheDocument();
    await waitFor(() => expect(screen.queryByText('Jason Gideon')).not.toBeInTheDocument());
    expect(screen.queryByRole('alert')).not.toBeInTheDocument();
  });

  it('loads a filtered roster from the initial query string', async () => {
    const fetchMock = stubApi();

    renderHome('/?season=2');

    await waitFor(() =>
      expect(fetchMock).toHaveBeenCalledWith('/api/characters?season=2', requestOptions),
    );
  });

  it('loads the season options from the API', async () => {
    const fetchMock = stubApi({
      seasons: () =>
        Promise.resolve(
          ok([
            createSeason({ id: 'season-1', seasonNumber: 1 }),
            createSeason({ id: 'season-2', seasonNumber: 2 }),
          ]),
        ),
    });

    renderHome();

    expect(await screen.findByRole('option', { name: 'All seasons' })).toBeInTheDocument();
    expect(screen.getByRole('option', { name: 'Season 1' })).toBeInTheDocument();
    expect(screen.getByRole('option', { name: 'Season 2' })).toBeInTheDocument();
    expect(fetchMock).toHaveBeenCalledWith('/api/seasons', requestOptions);
  });

  it('still renders the roster when the season options cannot be loaded', async () => {
    stubApi({
      seasons: () => Promise.reject(new Error('offline')),
    });

    renderHome();

    expect(await screen.findByText('Jason Gideon')).toBeInTheDocument();

    const select = screen.getByLabelText('Season');

    expect(within(select).getAllByRole('option')).toHaveLength(1);
    expect(select).toHaveDisplayValue('All seasons');
  });

  it('debounces filter requests until typing pauses', async () => {
    const fetchMock = stubApi();

    renderHome();

    await waitFor(() => expect(countCharacterRequests(fetchMock)).toBe(1));

    await userEvent.type(screen.getByLabelText('Character name'), 'G', { delay: 1 });

    expect(countCharacterRequests(fetchMock)).toBe(1);

    await waitFor(() => expect(countCharacterRequests(fetchMock)).toBe(2));
  });

  it('updates the URL and request when a character name is typed', async () => {
    const fetchMock = stubApi();

    renderHome('/?season=2');

    await userEvent.type(screen.getByLabelText('Character name'), 'Gideon');

    await waitFor(() =>
      expect(fetchMock).toHaveBeenCalledWith(
        '/api/characters?name=Gideon&season=2',
        requestOptions,
      ),
    );
  });

  it('updates the actor and season filters', async () => {
    const fetchMock = stubApi({
      seasons: () =>
        Promise.resolve(
          ok([
            createSeason({ id: 'season-1', seasonNumber: 1 }),
            createSeason({ id: 'season-2', seasonNumber: 2 }),
          ]),
        ),
    });

    renderHome();

    await userEvent.type(screen.getByLabelText('Actor name'), 'Mandy');
    await waitFor(() =>
      expect(fetchMock).toHaveBeenCalledWith('/api/characters?actorName=Mandy', requestOptions),
    );

    await screen.findByRole('option', { name: 'Season 2' });
    await userEvent.selectOptions(screen.getByLabelText('Season'), '2');

    await waitFor(() =>
      expect(fetchMock).toHaveBeenCalledWith(
        '/api/characters?actorName=Mandy&season=2',
        requestOptions,
      ),
    );
  });

  it('removes the season filter when the all seasons option is selected', async () => {
    const fetchMock = stubApi({
      seasons: () =>
        Promise.resolve(
          ok([
            createSeason({ id: 'season-1', seasonNumber: 1 }),
            createSeason({ id: 'season-2', seasonNumber: 2 }),
          ]),
        ),
    });

    renderHome('/?season=2');

    await screen.findByRole('option', { name: 'Season 2' });
    await userEvent.selectOptions(screen.getByLabelText('Season'), '');

    await waitFor(() =>
      expect(fetchMock).toHaveBeenLastCalledWith('/api/characters', requestOptions),
    );
    expect(screen.getByLabelText('Season')).toHaveValue('');
  });

  it('clears filters and restores the unfiltered request', async () => {
    const fetchMock = stubApi();

    renderHome('/?name=Gideon&actorName=Mandy&season=1');

    await screen.findByText('Jason Gideon');

    await userEvent.click(screen.getByRole('button', { name: 'Clear' }));

    await waitFor(() =>
      expect(fetchMock).toHaveBeenLastCalledWith('/api/characters', requestOptions),
    );
    expect(screen.getByLabelText('Character name')).toHaveValue('');
    expect(screen.getByLabelText('Actor name')).toHaveValue('');
    expect(screen.getByLabelText('Season')).toHaveValue('');
  });

  it('shows an error and retries the request', async () => {
    let characterAttempts = 0;
    const fetchMock = stubApi({
      characters: () => {
        characterAttempts += 1;

        return characterAttempts === 1
          ? Promise.reject(new Error('offline'))
          : Promise.resolve(ok([createCharacter()]));
      },
    });

    renderHome();

    expect(await screen.findByText('Failed to load characters.')).toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: 'Try again' }));

    expect(await screen.findByText('Jason Gideon')).toBeInTheDocument();
    await waitFor(() => expect(countCharacterRequests(fetchMock)).toBe(2));
  });

  it('shows an empty state when no characters match', async () => {
    stubApi({
      characters: () => Promise.resolve(ok([])),
    });

    renderHome();

    expect(await screen.findByText('No characters match those filters.')).toBeInTheDocument();
  });

  it('aborts an in-flight request and ignores its successful response', async () => {
    const initialRequest = deferred<ResponseLike>();
    const filteredRequest = deferred<ResponseLike>();
    let initialSignal: AbortSignal | undefined;

    const fetchMock = vi.fn().mockImplementation((url: string, options: RequestInit) => {
      if (url === '/api/seasons') {
        return Promise.resolve(ok([createSeason()]));
      }

      if (url === '/api/characters') {
        initialSignal = options.signal as AbortSignal;

        return initialRequest.promise;
      }

      return filteredRequest.promise;
    });

    vi.stubGlobal('fetch', fetchMock);

    renderHome();

    await waitFor(() => expect(fetchMock).toHaveBeenCalledWith('/api/characters', requestOptions));

    await userEvent.type(screen.getByLabelText('Character name'), 'Gideon');

    await waitFor(() => expect(initialSignal?.aborted).toBe(true));
    await waitFor(() =>
      expect(fetchMock).toHaveBeenCalledWith('/api/characters?name=Gideon', requestOptions),
    );

    filteredRequest.resolve(ok([createCharacter({ fullName: 'Spencer Reid' })]));
    expect(await screen.findByText('Spencer Reid')).toBeInTheDocument();

    initialRequest.resolve(ok([createCharacter()]));

    await waitFor(() => expect(screen.queryByText('Jason Gideon')).not.toBeInTheDocument());
  });

  it('aborts an in-flight request and ignores its failed response', async () => {
    const initialRequest = deferred<ResponseLike>();
    const filteredRequest = deferred<ResponseLike>();

    const fetchMock = vi.fn().mockImplementation((url: string) => {
      if (url === '/api/seasons') {
        return Promise.resolve(ok([createSeason()]));
      }

      return url === '/api/characters' ? initialRequest.promise : filteredRequest.promise;
    });

    vi.stubGlobal('fetch', fetchMock);

    renderHome();

    await waitFor(() => expect(fetchMock).toHaveBeenCalledWith('/api/characters', requestOptions));

    await userEvent.type(screen.getByLabelText('Character name'), 'Gideon');

    await waitFor(() =>
      expect(fetchMock).toHaveBeenCalledWith('/api/characters?name=Gideon', requestOptions),
    );

    filteredRequest.resolve(ok([createCharacter({ fullName: 'Spencer Reid' })]));
    expect(await screen.findByText('Spencer Reid')).toBeInTheDocument();

    initialRequest.reject(new Error('offline'));

    await waitFor(() =>
      expect(screen.queryByText('Failed to load characters.')).not.toBeInTheDocument(),
    );
    expect(screen.getByText('Spencer Reid')).toBeInTheDocument();
  });
});
