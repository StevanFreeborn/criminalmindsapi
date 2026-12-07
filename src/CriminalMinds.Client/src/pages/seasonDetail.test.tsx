import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { afterEach, describe, expect, it, vi } from 'vitest';

import SeasonDetail from './seasonDetail';
import { createEpisode, createSeason } from '../test/factories';

function renderSeason(number = 1) {
  return render(
    <MemoryRouter initialEntries={[`/seasons/${number}`]}>
      <Routes>
        <Route
          path='/seasons/:number'
          element={<SeasonDetail />}
        />
      </Routes>
    </MemoryRouter>,
  );
}

function ok(data: unknown) {
  return {
    ok: true,
    json: () => Promise.resolve(data),
  };
}

function successfulFetch(season = createSeason(), episodes = [createEpisode()]) {
  return vi.fn().mockImplementation((url: string) => {
    if (url === '/api/seasons/1') {
      return Promise.resolve(ok(season));
    }

    if (url === '/api/episodes?season=1') {
      return Promise.resolve(ok(episodes));
    }

    return Promise.reject(new Error(`Unexpected URL: ${url}`));
  });
}

describe('SeasonDetail', () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it('shows a loading state while the season is requested', () => {
    vi.stubGlobal('fetch', vi.fn().mockReturnValue(new Promise(() => undefined)));

    renderSeason();

    expect(screen.getByRole('status', { name: 'Loading' })).toBeInTheDocument();
  });

  it('renders the season header and episode table', async () => {
    vi.stubGlobal('fetch', successfulFetch());

    renderSeason();

    expect(await screen.findByRole('heading', { name: 'Season 1' })).toBeInTheDocument();
    expect(screen.getByText(/22 episodes/)).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Extreme Aggressor' })).toHaveAttribute(
      'href',
      '/episodes/1',
    );
    expect(screen.getByRole('link', { name: /Back to seasons/ })).toHaveAttribute(
      'href',
      '/seasons',
    );
  });

  it('handles a season without an episode count', async () => {
    vi.stubGlobal(
      'fetch',
      successfulFetch(createSeason({ numberOfEpisodes: null }), [createEpisode()]),
    );

    renderSeason();

    expect(await screen.findByText(/Unknown episodes/)).toBeInTheDocument();
  });

  it('shows an empty episode state', async () => {
    vi.stubGlobal('fetch', successfulFetch(createSeason(), []));

    renderSeason();

    expect(await screen.findByText('No episodes found.')).toBeInTheDocument();
  });

  it('shows an error and retries the request', async () => {
    const fetchMock = vi.fn().mockRejectedValue(new Error('offline'));

    vi.stubGlobal('fetch', fetchMock);

    renderSeason();

    expect(await screen.findByText('Failed to load season.')).toBeInTheDocument();

    fetchMock.mockImplementation(successfulFetch());

    await userEvent.click(screen.getByRole('button', { name: 'Try again' }));

    expect(await screen.findByRole('heading', { name: 'Season 1' })).toBeInTheDocument();
    await waitFor(() => expect(fetchMock).toHaveBeenCalledTimes(4));
  });
});
