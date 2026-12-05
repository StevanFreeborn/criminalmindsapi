import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';

import Footer from './footer';

describe('Footer', () => {
  it('renders the copyright and social links', () => {
    render(<Footer />);

    expect(screen.getByText(/mindsapi © 2026/)).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'GitHub repository' })).toHaveAttribute(
      'href',
      'https://github.com/StevanFreeborn/criminalmindsapi',
    );
    expect(screen.getByRole('link', { name: 'Personal website' })).toHaveAttribute(
      'href',
      'https://stevanfreeborn.com',
    );
    expect(screen.getByRole('link', { name: 'Email' })).toHaveAttribute(
      'href',
      'mailto:stevan.freeborn@gmail.com',
    );
  });
});
