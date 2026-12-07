import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { afterEach, describe, expect, it, vi } from 'vitest';

import CharacterDetail from './characterDetail';
import { createCharacter } from '../test/factories';

function renderCharacter(id = '5032c56e-ec48-5830-ba22-e1989d98ac64') {
  return render(
    <MemoryRouter initialEntries={[`/characters/${id}`]}>
      <Routes>
        <Route
          path='/characters/:id'
          element={<CharacterDetail />}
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

describe('CharacterDetail', () => {
  afterEach(() => {
    vi.unstubAllGlobals();
  });

  it('shows a loading state while the character is requested', () => {
    vi.stubGlobal('fetch', vi.fn().mockReturnValue(new Promise(() => undefined)));

    renderCharacter();

    expect(screen.getByRole('status', { name: 'Loading' })).toBeInTheDocument();
  });

  it('renders the character profile and season links', async () => {
    const character = createCharacter();

    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(ok(character)));

    renderCharacter();

    expect(await screen.findByRole('heading', { name: 'Jason Gideon' })).toBeInTheDocument();
    expect(screen.getByText('Portrayed by Mandy Patinkin')).toBeInTheDocument();
    expect(screen.getByText('Jason Gideon was a criminal profiler.')).toBeInTheDocument();
    expect(screen.getByRole('img', { name: 'Jason Gideon' })).toHaveAttribute(
      'src',
      '/characters/jason-gideon.png',
    );
    expect(screen.getByRole('link', { name: 'Season 1' })).toHaveAttribute('href', '/seasons/1');
    expect(screen.getByRole('link', { name: 'Season 2' })).toHaveAttribute('href', '/seasons/2');
    expect(screen.getByRole('link', { name: 'Season 3' })).toHaveAttribute('href', '/seasons/3');
    expect(screen.getByText('Extreme Aggressor')).toBeInTheDocument();
    expect(screen.getByText('In Name and Blood')).toBeInTheDocument();
  });

  it('shows a biography fallback when none is available', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(ok(createCharacter({ bio: null }))));

    renderCharacter();

    expect(await screen.findByText('No biography available.')).toBeInTheDocument();
  });

  it('shows an error and retries the request', async () => {
    const fetchMock = vi
      .fn()
      .mockRejectedValueOnce(new Error('offline'))
      .mockResolvedValue(ok(createCharacter()));

    vi.stubGlobal('fetch', fetchMock);

    renderCharacter();

    expect(await screen.findByText('Failed to load character.')).toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: 'Try again' }));

    expect(await screen.findByRole('heading', { name: 'Jason Gideon' })).toBeInTheDocument();
    expect(fetchMock).toHaveBeenCalledTimes(2);
  });
});
