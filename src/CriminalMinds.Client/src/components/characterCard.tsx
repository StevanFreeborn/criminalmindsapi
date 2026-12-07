import { Card, Table } from 'react-bootstrap';
import { Link } from 'react-router-dom';

import type { Character } from '../types';
import CharacterImage from './characterImage';

type CharacterCardProps = {
  character: Character;
};

export default function CharacterCard({ character }: CharacterCardProps) {
  return (
    <Card
      style={{ width: '100%', maxWidth: '22rem' }}
      className='p-1 m-3'
    >
      <Link
        to={`/characters/${character.id}`}
        aria-label={`View ${character.fullName}`}
      >
        <CharacterImage
          image={character.image}
          name={character.fullName}
        />
      </Link>

      <Card.Body>
        <Card.Title>
          <Link
            to={`/characters/${character.id}`}
            className='link-dark text-decoration-none'
          >
            {character.fullName}
          </Link>
        </Card.Title>

        <Table>
          <tbody>
            <tr>
              <td className='fw-bold'>First Episode:</td>
              <td>{character.firstEpisode}</td>
            </tr>

            <tr>
              <td className='fw-bold'>Last Episode:</td>
              <td>{character.lastEpisode}</td>
            </tr>
          </tbody>
        </Table>
      </Card.Body>
    </Card>
  );
}
