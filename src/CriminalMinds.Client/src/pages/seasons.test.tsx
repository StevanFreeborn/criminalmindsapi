import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { afterEach, describe, expect, it, vi } from 'vitest';

import Seasons from './seasons';
import { createSeason } from '../test/factories';

function renderSeasons() {
  return render(
    <MemoryRouter>
      <Seasons />
    </MemoryRouter>,
  );
}

function ok(data: unknown) {
  return {
    ok: true,
    json: () => Promise.resolve(data),
  };
}

describe('Seasons', () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it('shows a loading state while seasons are requested', () => {
    vi.stubGlobal('fetch', vi.fn().mockReturnValue(new Promise(() => undefined)));

    renderSeasons();

    expect(screen.getByRole('status', { name: 'Loading' })).toBeInTheDocument();
  });

  it('renders season cards', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValue(ok([createSeason(), createSeason({ id: 'season-2', seasonNumber: 2 })]));

    vi.stubGlobal('fetch', fetchMock);

    renderSeasons();

    expect(await screen.findByRole('link', { name: 'View season 1 details' })).toHaveAttribute(
      'href',
      '/seasons/1',
    );
    expect(screen.getByRole('link', { name: 'View season 2 details' })).toHaveAttribute(
      'href',
      '/seasons/2',
    );
    expect(fetchMock).toHaveBeenCalledWith('/api/seasons', {
      headers: { 'x-api-version': '1' },
    });
  });

  it('shows an empty state when no seasons exist', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(ok([])));

    renderSeasons();

    expect(await screen.findByText('No seasons found.')).toBeInTheDocument();
  });

  it('shows an error and retries the request', async () => {
    const fetchMock = vi
      .fn()
      .mockRejectedValueOnce(new Error('offline'))
      .mockResolvedValue(ok([createSeason()]));

    vi.stubGlobal('fetch', fetchMock);

    renderSeasons();

    expect(await screen.findByText('Failed to load seasons.')).toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: 'Try again' }));

    expect(await screen.findByRole('link', { name: 'View season 1 details' })).toBeInTheDocument();
    await waitFor(() => expect(fetchMock).toHaveBeenCalledTimes(2));
  });
});
