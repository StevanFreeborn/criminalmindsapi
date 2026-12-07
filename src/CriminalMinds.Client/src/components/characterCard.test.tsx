import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it } from 'vitest';

import CharacterCard from './characterCard';
import { createCharacter } from '../test/factories';

describe('CharacterCard', () => {
  it('renders linked character details and the image fallback sources', () => {
    render(
      <MemoryRouter>
        <CharacterCard character={createCharacter()} />
      </MemoryRouter>,
    );

    expect(screen.getByText('Jason Gideon')).toBeInTheDocument();

    const image = screen.getByRole('img', { name: 'Jason Gideon' });
    const picture = image.closest('picture');

    expect(image).toHaveAttribute('src', '/characters/jason-gideon.png');
    expect(image).toHaveClass('character-card-image');
    expect(image).toHaveAttribute('loading', 'lazy');
    expect(image).toHaveAttribute('decoding', 'async');
    expect(picture).toHaveClass('character-card-picture');
    expect(picture?.querySelector('source[type="image/avif"]')).toHaveAttribute(
      'srcset',
      '/characters/jason-gideon.avif',
    );
    expect(picture?.querySelector('source[type="image/webp"]')).toHaveAttribute(
      'srcset',
      '/characters/jason-gideon.webp',
    );

    expect(screen.getByRole('link', { name: 'Jason Gideon' })).toHaveAttribute(
      'href',
      '/characters/5032c56e-ec48-5830-ba22-e1989d98ac64',
    );
    expect(screen.getByRole('link', { name: 'View Jason Gideon' })).toHaveAttribute(
      'href',
      '/characters/5032c56e-ec48-5830-ba22-e1989d98ac64',
    );
    expect(screen.getByText('Extreme Aggressor')).toBeInTheDocument();
    expect(screen.getByText('In Name and Blood')).toBeInTheDocument();
  });

  it('falls back to the site icon when no image is available', () => {
    render(
      <MemoryRouter>
        <CharacterCard character={createCharacter({ image: null })} />
      </MemoryRouter>,
    );

    const image = screen.getByRole('img', { name: 'Jason Gideon' });

    expect(image).toHaveAttribute('src', '/favicon.svg');
    expect(image.closest('picture')?.querySelectorAll('source')).toHaveLength(0);
  });
});
