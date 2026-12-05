import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';

import AboutSection from './aboutSection';

describe('AboutSection', () => {
  it('renders the header and description', () => {
    render(<AboutSection section={{ header: 'Who', description: 'A test description.' }} />);

    expect(screen.getByRole('heading', { level: 4, name: 'Who' })).toBeInTheDocument();
    expect(screen.getByText('A test description.')).toBeInTheDocument();
  });
});
