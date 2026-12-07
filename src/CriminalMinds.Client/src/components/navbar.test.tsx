import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it } from 'vitest';

import NavBar from './navbar';

describe('NavBar', () => {
  it('renders the brand and primary navigation', () => {
    render(
      <MemoryRouter>
        <NavBar />
      </MemoryRouter>,
    );

    expect(screen.getByRole('img', { name: 'logo' })).toHaveAttribute('src', '/favicon.svg');
    expect(screen.getByRole('link', { name: 'Home' })).toHaveAttribute('href', '/');
    expect(screen.getByRole('link', { name: 'Seasons' })).toHaveAttribute('href', '/seasons');
    expect(screen.getByRole('link', { name: 'About' })).toHaveAttribute('href', '/about');
    expect(screen.getByRole('link', { name: 'Documentation' })).toHaveAttribute('href', '/docs');
    expect(screen.getByRole('button')).toHaveAttribute('aria-controls', 'basic-navbar-nav');
  });
});
