import { useEffect, useState } from 'react';

import CardHolder from '../components/cardHolder';
import CharacterCard from '../components/characterCard';
import Greeting from '../components/greeting';
import Loading from '../components/loading';
import LoadingError from '../components/loadingError';
import { getCharacters } from '../services/characterService';
import type { Character } from '../types';

const failureMessage = 'Failed to load characters.';

export default function Home() {
  const [characters, setCharacters] = useState<Character[]>([]);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  const loadCharacters = async () => {
    try {
      const result = await getCharacters();

      setCharacters(result);
      setErrorMessage(null);
    } catch {
      setErrorMessage(failureMessage);
    }
  };

  useEffect(() => {
    void loadCharacters();
  }, []);

  const handleTryAgain = async () => {
    setErrorMessage(null);

    await loadCharacters();
  };

  return (
    <>
      <Greeting />

      {characters.length > 0 ? (
        <CardHolder>
          {characters.map((character) => (
            <CharacterCard character={character} key={character.id} />
          ))}
        </CardHolder>
      ) : errorMessage ? (
        <LoadingError message={errorMessage} handleClick={handleTryAgain} />
      ) : (
        <Loading />
      )}
    </>
  );
}
