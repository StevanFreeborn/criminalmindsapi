import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it } from 'vitest';

import SeasonCard from './seasonCard';
import { createSeason } from '../test/factories';

describe('SeasonCard', () => {
  it('renders season metadata and a full-card link with an explicit action', () => {
    const { container } = render(
      <MemoryRouter>
        <SeasonCard season={createSeason()} />
      </MemoryRouter>,
    );

    const link = screen.getByRole('link', { name: 'View season 1 details' });

    expect(link).toHaveAttribute('href', '/seasons/1');
    expect(link).toContainElement(container.querySelector('.card'));
    expect(screen.getByText(/View season details/)).toBeInTheDocument();
    expect(screen.getByText('22 episodes')).toBeInTheDocument();
    expect(screen.getByText(/Sep 22, 2005/)).toBeInTheDocument();
    expect(screen.getByText(/May 10, 2006/)).toBeInTheDocument();
  });

  it('handles missing episode counts and dates', () => {
    render(
      <MemoryRouter>
        <SeasonCard
          season={createSeason({
            numberOfEpisodes: null,
            dateFirstAired: null,
            dateLastAired: null,
          })}
        />
      </MemoryRouter>,
    );

    expect(screen.getByText('Unknown episodes')).toBeInTheDocument();
    expect(screen.getAllByText(/Unknown/)).toHaveLength(2);
  });
});
