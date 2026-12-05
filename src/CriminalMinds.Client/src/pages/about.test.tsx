import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';

import About from './about';

describe('About', () => {
  it('renders every about section', () => {
    render(<About />);

    expect(screen.getByRole('heading', { level: 1, name: 'Wheels up...' })).toBeInTheDocument();
    expect(screen.getByRole('heading', { level: 4, name: 'Who' })).toBeInTheDocument();
    expect(screen.getByRole('heading', { level: 4, name: 'What' })).toBeInTheDocument();
    expect(screen.getByRole('heading', { level: 4, name: 'Why' })).toBeInTheDocument();
    expect(screen.getByRole('heading', { level: 4, name: 'Issues' })).toBeInTheDocument();
    expect(screen.getByRole('heading', { level: 4, name: 'Contact' })).toBeInTheDocument();
    expect(screen.getByRole('heading', { level: 4, name: 'License' })).toBeInTheDocument();
  });
});
