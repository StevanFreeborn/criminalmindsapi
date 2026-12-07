import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it } from 'vitest';

import EpisodeTable from './episodeTable';
import { createEpisode } from '../test/factories';

describe('EpisodeTable', () => {
  it('renders episode rows with links and formatted metadata', () => {
    render(
      <MemoryRouter>
        <EpisodeTable episodes={[createEpisode()]} />
      </MemoryRouter>,
    );

    expect(screen.getByRole('link', { name: 'Extreme Aggressor' })).toHaveAttribute(
      'href',
      '/episodes/1',
    );
    expect(screen.getByText('1')).toBeInTheDocument();
    expect(screen.getByText('Sep 22, 2005')).toBeInTheDocument();
    expect(screen.getByText('19.57M')).toBeInTheDocument();
  });

  it('renders an empty state when there are no episodes', () => {
    render(<EpisodeTable episodes={[]} />);

    expect(screen.getByText('No episodes found.')).toBeInTheDocument();
  });
});
