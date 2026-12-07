import { Card } from 'react-bootstrap';
import { Link } from 'react-router-dom';

import { formatDate } from '../formatters';
import type { Season } from '../types';

type SeasonCardProps = {
  season: Season;
};

export default function SeasonCard({ season }: SeasonCardProps) {
  return (
    <Link
      to={`/seasons/${season.seasonNumber}`}
      aria-label={`View season ${season.seasonNumber} details`}
      className='season-card-link d-block h-100 text-decoration-none link-dark'
    >
      <Card className='season-card h-100'>
        <Card.Body className='d-flex flex-column'>
          <Card.Title>Season {season.seasonNumber}</Card.Title>

          <Card.Text>{season.numberOfEpisodes ?? 'Unknown'} episodes</Card.Text>

          <Card.Text className='text-muted small mb-0'>
            {formatDate(season.dateFirstAired)} &ndash; {formatDate(season.dateLastAired)}
          </Card.Text>

          <span className='text-danger fw-semibold mt-3'>View season details &rarr;</span>
        </Card.Body>
      </Card>
    </Link>
  );
}
