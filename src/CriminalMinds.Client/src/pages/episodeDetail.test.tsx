import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { afterEach, describe, expect, it, vi } from 'vitest';

import EpisodeDetail from './episodeDetail';
import { createEpisode } from '../test/factories';

function renderEpisode(number = 1) {
  return render(
    <MemoryRouter initialEntries={[`/episodes/${number}`]}>
      <Routes>
        <Route
          path='/episodes/:number'
          element={<EpisodeDetail />}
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

describe('EpisodeDetail', () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it('shows a loading state while the episode is requested', () => {
    vi.stubGlobal('fetch', vi.fn().mockReturnValue(new Promise(() => undefined)));

    renderEpisode();

    expect(screen.getByRole('status', { name: 'Loading' })).toBeInTheDocument();
  });

  it('renders the episode details', async () => {
    const fetchMock = vi.fn().mockResolvedValue(
      ok(
        createEpisode({
          writtenBy: ['Jeff Davis', 'Aaron Zelman'],
        }),
      ),
    );

    vi.stubGlobal('fetch', fetchMock);

    renderEpisode();

    expect(await screen.findByRole('heading', { name: 'Extreme Aggressor' })).toBeInTheDocument();
    expect(screen.getByText(/Season 1/)).toBeInTheDocument();
    expect(screen.getByText('Richard Shepard')).toBeInTheDocument();
    expect(screen.getByText('Jeff Davis, Aaron Zelman')).toBeInTheDocument();
    expect(screen.getByText('19.57M')).toBeInTheDocument();
    expect(screen.getByRole('link', { name: /Back to season/ })).toHaveAttribute(
      'href',
      '/seasons/1',
    );
    expect(fetchMock).toHaveBeenCalledWith('/api/episodes/1', {
      headers: { 'x-api-version': '1' },
    });
  });

  it('shows a summary fallback when no summary is available', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(ok(createEpisode({ summary: null }))));

    renderEpisode();

    expect(await screen.findByText('No summary available.')).toBeInTheDocument();
  });

  it('shows an error and retries the request', async () => {
    const fetchMock = vi
      .fn()
      .mockRejectedValueOnce(new Error('offline'))
      .mockResolvedValue(ok(createEpisode()));

    vi.stubGlobal('fetch', fetchMock);

    renderEpisode();

    expect(await screen.findByText('Failed to load episode.')).toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: 'Try again' }));

    expect(await screen.findByRole('heading', { name: 'Extreme Aggressor' })).toBeInTheDocument();
    await waitFor(() => expect(fetchMock).toHaveBeenCalledTimes(2));
  });
});
