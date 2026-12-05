import { Card, Table } from 'react-bootstrap';

import type { Character } from '../types';

type CharacterCardProps = {
  character: Character;
};

export default function CharacterCard({ character }: CharacterCardProps) {
  const image = character.image
    ? new URL(character.image, window.location.origin).pathname
    : '/favicon.svg';

  return (
    <Card
      style={{ width: '22rem' }}
      className='p-1 m-3'
    >
      <Card.Img
        variant='top'
        src={image}
        width='100%'
        alt={character.fullName}
      />

      <Card.Body>
        <Card.Title>{character.fullName}</Card.Title>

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
