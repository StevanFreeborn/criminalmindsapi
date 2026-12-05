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
});
