import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it, vi } from 'vitest';

import LoadingError from './loadingError';

describe('LoadingError', () => {
  it('renders the message and retries when clicked', async () => {
    const handleClick = vi.fn();

    render(
      <LoadingError
        message='Failed to load characters.'
        handleClick={handleClick}
      />,
    );

    expect(screen.getByText('Failed to load characters.')).toBeInTheDocument();

    await userEvent.click(screen.getByRole('button', { name: 'Try again' }));

    expect(handleClick).toHaveBeenCalledOnce();
  });
});
