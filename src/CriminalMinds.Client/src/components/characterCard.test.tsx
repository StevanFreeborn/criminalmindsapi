import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';

import CharacterCard from './characterCard';
import { createCharacter } from '../test/factories';

describe('CharacterCard', () => {
  it('renders the character image and episode details', () => {
    render(<CharacterCard character={createCharacter()} />);

    expect(screen.getByText('Jason Gideon')).toBeInTheDocument();

    const image = screen.getByRole('img', { name: 'Jason Gideon' });

    expect(image).toHaveAttribute('src', '/characters/jason-gideon.png');
    expect(image).toHaveClass('character-card-image');
    expect(image).toHaveAttribute('loading', 'lazy');
    expect(image).toHaveAttribute('decoding', 'async');

    const picture = image.closest('picture');

    expect(picture).not.toBeNull();
    expect(picture?.querySelector('source[type="image/avif"]')).toHaveAttribute(
      'srcset',
      '/characters/jason-gideon.avif',
    );
    expect(picture?.querySelector('source[type="image/webp"]')).toHaveAttribute(
      'srcset',
      '/characters/jason-gideon.webp',
    );
    expect(screen.getByText('Extreme Aggressor')).toBeInTheDocument();
    expect(screen.getByText('In Name and Blood')).toBeInTheDocument();
  });

  it('falls back to the site icon when no image is available', () => {
    render(<CharacterCard character={createCharacter({ image: null })} />);

    const image = screen.getByRole('img', { name: 'Jason Gideon' });

    expect(image).toHaveAttribute('src', '/favicon.svg');
    expect(image.closest('picture')?.querySelectorAll('source')).toHaveLength(0);
  });
});
