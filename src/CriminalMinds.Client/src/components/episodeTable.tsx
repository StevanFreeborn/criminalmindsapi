import { Table } from 'react-bootstrap';
import { Link } from 'react-router-dom';

import { formatDate, formatViewers } from '../formatters';
import type { Episode } from '../types';
import EmptyState from './emptyState';

type EpisodeTableProps = {
  episodes: Episode[];
};

export default function EpisodeTable({ episodes }: EpisodeTableProps) {
  if (episodes.length === 0) {
    return <EmptyState message='No episodes found.' />;
  }

  return (
    <Table
      responsive
      hover
      className='align-middle'
    >
      <thead>
        <tr>
          <th scope='col'>#</th>
          <th scope='col'>Title</th>
          <th scope='col'>Air date</th>
          <th scope='col'>Viewers</th>
        </tr>
      </thead>

      <tbody>
        {episodes.map(episode => (
          <tr key={episode.id}>
            <td>{episode.numberInSeason}</td>
            <td>
              <Link
                to={`/episodes/${episode.numberInSeries}`}
                className='link-dark'
              >
                {episode.title}
              </Link>
            </td>
            <td>{formatDate(episode.airDate)}</td>
            <td>{formatViewers(episode.usViewersInMillions)}</td>
          </tr>
        ))}
      </tbody>
    </Table>
  );
}
