import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';

import Greeting from './greeting';

describe('Greeting', () => {
  it('introduces the api and links to the documentation', () => {
    render(<Greeting />);

    expect(
      screen.getByRole('heading', { level: 1, name: /The Criminal Minds API/i }),
    ).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'documentation' })).toHaveAttribute('href', '/docs');
    expect(screen.getByText(/programmatically generated using Scalar/i)).toBeInTheDocument();
    expect(screen.getByText(/10,000 requests a day/i)).toBeInTheDocument();
  });
});
