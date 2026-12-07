type CharacterImageProps = {
  image: string | null;
  name: string;
  className?: string;
  imageClassName?: string;
};

export default function CharacterImage({
  image,
  name,
  className,
  imageClassName,
}: CharacterImageProps) {
  const src = image ? new URL(image, window.location.origin).pathname : '/favicon.svg';
  const hasModernImageFormats = src.endsWith('.png');
  const avifImage = hasModernImageFormats ? src.replace(/\.png$/, '.avif') : src;
  const webpImage = hasModernImageFormats ? src.replace(/\.png$/, '.webp') : src;

  return (
    <picture className={className ?? 'character-card-picture'}>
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
        src={src}
        className={imageClassName ?? 'character-card-image'}
        loading='lazy'
        decoding='async'
        alt={name}
      />
    </picture>
  );
}
