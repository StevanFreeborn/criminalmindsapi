import { useEffect, useState } from 'react';

import CardHolder from '../components/cardHolder';
import CharacterCard from '../components/characterCard';
import Greeting from '../components/greeting';
import Loading from '../components/loading';
import LoadingError from '../components/loadingError';
import { getCharacters } from '../services/characterService';
import type { Character } from '../types';

const failureMessage = 'Failed to load characters.';

type LoadResult = {
  characters: Character[];
  errorMessage: string | null;
};

async function fetchCharacters(): Promise<LoadResult> {
  try {
    return {
      characters: await getCharacters(),
      errorMessage: null,
    };
  } catch {
    return {
      characters: [],
      errorMessage: failureMessage,
    };
  }
}

export default function Home() {
  const [characters, setCharacters] = useState<Character[]>([]);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  useEffect(() => {
    void (async () => {
      const result = await fetchCharacters();

      setCharacters(result.characters);
      setErrorMessage(result.errorMessage);
    })();
  }, []);

  const handleTryAgain = () => {
    void (async () => {
      setErrorMessage(null);

      const result = await fetchCharacters();

      setCharacters(result.characters);
      setErrorMessage(result.errorMessage);
    })();
  };

  return (
    <>
      <Greeting />

      {characters.length > 0 ? (
        <CardHolder>
          {characters.map(character => (
            <CharacterCard
              character={character}
              key={character.id}
            />
          ))}
        </CardHolder>
      ) : errorMessage ? (
        <LoadingError
          message={errorMessage}
          handleClick={handleTryAgain}
        />
      ) : (
        <Loading />
      )}
    </>
  );
}
