import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it, vi } from 'vitest';

import App from './App';

vi.mock('./pages/home', () => ({
  default: () => <div>home page</div>,
}));

vi.mock('./pages/about', () => ({
  default: () => <div>about page</div>,
}));

vi.mock('./pages/characterDetail', () => ({
  default: () => <div>character detail page</div>,
}));

vi.mock('./pages/seasons', () => ({
  default: () => <div>seasons page</div>,
}));

vi.mock('./pages/seasonDetail', () => ({
  default: () => <div>season detail page</div>,
}));

vi.mock('./pages/episodeDetail', () => ({
  default: () => <div>episode detail page</div>,
}));

describe('App', () => {
  it('renders the home page at the root route', () => {
    render(
      <MemoryRouter initialEntries={['/']}>
        <App />
      </MemoryRouter>,
    );

    expect(screen.getByText('home page')).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Documentation' })).toHaveAttribute('href', '/docs');
    expect(screen.getByText(/mindsapi © 2026/)).toBeInTheDocument();
  });

  it('renders the about page at the about route', () => {
    render(
      <MemoryRouter initialEntries={['/about']}>
        <App />
      </MemoryRouter>,
    );

    expect(screen.getByText('about page')).toBeInTheDocument();
  });

  it('renders the seasons page at the seasons route', () => {
    render(
      <MemoryRouter initialEntries={['/seasons']}>
        <App />
      </MemoryRouter>,
    );

    expect(screen.getByText('seasons page')).toBeInTheDocument();
  });

  it('renders the character detail page at the character route', () => {
    render(
      <MemoryRouter initialEntries={['/characters/123']}>
        <App />
      </MemoryRouter>,
    );

    expect(screen.getByText('character detail page')).toBeInTheDocument();
  });

  it('renders the season detail page at the season route', () => {
    render(
      <MemoryRouter initialEntries={['/seasons/1']}>
        <App />
      </MemoryRouter>,
    );

    expect(screen.getByText('season detail page')).toBeInTheDocument();
  });

  it('renders the episode detail page at the episode route', () => {
    render(
      <MemoryRouter initialEntries={['/episodes/1']}>
        <App />
      </MemoryRouter>,
    );

    expect(screen.getByText('episode detail page')).toBeInTheDocument();
  });
});
