import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';

import CharacterImage from './characterImage';

describe('CharacterImage', () => {
  it('renders modern image sources and a custom frame', () => {
    render(
      <CharacterImage
        image='/characters/jason-gideon.png'
        name='Jason Gideon'
        className='custom-picture'
        imageClassName='custom-image'
      />,
    );

    const image = screen.getByRole('img', { name: 'Jason Gideon' });
    const picture = image.closest('picture');

    expect(picture).toHaveClass('custom-picture');
    expect(image).toHaveClass('custom-image');
    expect(image).toHaveAttribute('src', '/characters/jason-gideon.png');
    expect(picture?.querySelector('source[type="image/avif"]')).toHaveAttribute(
      'srcset',
      '/characters/jason-gideon.avif',
    );
    expect(picture?.querySelector('source[type="image/webp"]')).toHaveAttribute(
      'srcset',
      '/characters/jason-gideon.webp',
    );
  });

  it('falls back to the site icon with the default classes', () => {
    render(
      <CharacterImage
        image={null}
        name='Jason Gideon'
      />,
    );

    const image = screen.getByRole('img', { name: 'Jason Gideon' });
    const picture = image.closest('picture');

    expect(image).toHaveAttribute('src', '/favicon.svg');
    expect(picture).toHaveClass('character-card-picture');
    expect(picture?.querySelectorAll('source')).toHaveLength(0);
  });
});
