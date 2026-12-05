import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';

import CardHolder from './cardHolder';

describe('CardHolder', () => {
  it('renders its children', () => {
    render(
      <CardHolder>
        <div>card content</div>
      </CardHolder>,
    );

    expect(screen.getByText('card content')).toBeInTheDocument();
  });
});
