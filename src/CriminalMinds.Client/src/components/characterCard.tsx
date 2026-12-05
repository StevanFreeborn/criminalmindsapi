import { Card, Table } from 'react-bootstrap';

import type { Character } from '../types';

type CharacterCardProps = {
  character: Character;
};

export default function CharacterCard({ character }: CharacterCardProps) {
  const image = character.image
    ? new URL(character.image, window.location.origin).pathname
    : '/favicon.svg';
  const hasModernImageFormats = image.endsWith('.png');
  const avifImage = hasModernImageFormats ? image.replace(/\.png$/, '.avif') : image;
  const webpImage = hasModernImageFormats ? image.replace(/\.png$/, '.webp') : image;

  return (
    <Card
      style={{ width: '100%', maxWidth: '22rem' }}
      className='p-1 m-3'
    >
      <picture className='character-card-picture'>
        {hasModernImageFormats ? (
          <>
            <source
              srcSet={avifImage}
              type='image/avif'
            />
            <source
              srcSet={webpImage}
              type='image/webp'
            />
          </>
        ) : null}

        <img
          src={image}
          className='card-img-top character-card-image'
          loading='lazy'
          decoding='async'
          alt={character.fullName}
        />
      </picture>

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
