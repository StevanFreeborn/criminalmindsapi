import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { afterEach, describe, expect, it, vi } from 'vitest';

import Home from './home';
import { createCharacter } from '../test/factories';

describe('Home', () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it('shows a loading state while characters are requested', () => {
    vi.stubGlobal('fetch', vi.fn().mockReturnValue(new Promise(() => undefined)));

    render(<Home />);

    expect(screen.getByRole('status', { name: 'Loading' })).toBeInTheDocument();
  });

  it('renders character cards once characters are loaded', async () => {
    vi.stubGlobal(
      'fetch',
      vi.fn().mockResolvedValue({
        ok: true,
        json: () =>
          Promise.resolve([
            createCharacter(),
            createCharacter({
              id: '2c41e41a-2ae8-5fe4-b9f1-7bd0906f8e24',
              fullName: 'Spencer Reid',
            }),
          ]),
      }),
    );

    render(<Home />);

    expect(await screen.findByText('Jason Gideon')).toBeInTheDocument();
    expect(screen.getByText('Spencer Reid')).toBeInTheDocument();
  });

  it('shows an error and retries the request', async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce({ ok: false, status: 500 })
      .mockResolvedValueOnce({
        ok: true,
        json: () => Promise.resolve([createCharacter()]),
      });

    vi.stubGlobal('fetch', fetchMock);

    render(<Home />);

    expect(await screen.findByText('Failed to load characters.')).toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: 'Try again' }));

    expect(await screen.findByText('Jason Gideon')).toBeInTheDocument();
    await waitFor(() => expect(fetchMock).toHaveBeenCalledTimes(2));
  });

  it('shows an error when the network request rejects', async () => {
    vi.stubGlobal('fetch', vi.fn().mockRejectedValue(new Error('offline')));

    render(<Home />);

    expect(await screen.findByText('Failed to load characters.')).toBeInTheDocument();
  });
});
