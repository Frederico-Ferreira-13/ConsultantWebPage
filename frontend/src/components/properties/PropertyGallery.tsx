
import { useEffect, useMemo, useState } from "react";

import type {
  Property,
  PropertyMedia,
} from "../../types/property";

// Props recebidas pelo componente.
interface PropertyGalleryProps {
  property: Property;
}

export default function PropertyGallery({
  property,
}: PropertyGalleryProps) {
  // Seleciono apenas os media do tipo imagem.
  const images = useMemo<PropertyMedia[]>(() => {
    return (property.media ?? [])
      .filter(
        (item) =>
          item.mediaType.toLowerCase() === "image" &&
          Boolean(item.mediaUrl?.trim())
      )
      .sort((a, b) => Number(b.isMain) - Number(a.isMain));
  }, [property.media]);

  const [selectedIndex, setSelectedIndex] =
    useState<number>(0);

  const [isFullscreen, setIsFullscreen] =
    useState<boolean>(false);

  // Sempre que o imóvel muda, volto à primeira imagem.
  useEffect(() => {
    setSelectedIndex(0);
    setIsFullscreen(false);
  }, [property.realEstateId]);

  // Impede que o índice fique fora da coleção.
  const currentIndex = Math.min(
    selectedIndex,
    Math.max(images.length - 1, 0)
  );

  // Imagem atualmente selecionada.
  const selectedImage = images[currentIndex];

  const nextImage = (): void => {
    if (images.length === 0) return;

    setSelectedIndex(
      (current) => (current + 1) % images.length
    );
  };

  const previousImage = (): void => {
    if (images.length === 0) return;

    setSelectedIndex(
      (current) =>
        (current - 1 + images.length) % images.length
    );
  };

  // Permite navegar pelas imagens no visualizador.
  useEffect(() => {
    if (!isFullscreen) return;

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === "Escape") {
        setIsFullscreen(false);
      }

      if (event.key === "ArrowRight") {
        nextImage();
      }

      if (event.key === "ArrowLeft") {
        previousImage();
      }
    };

    const previousOverflow = document.body.style.overflow;
    document.body.style.overflow = "hidden";

    document.addEventListener("keydown", handleKeyDown);

    return () => {
      document.removeEventListener(
        "keydown",
        handleKeyDown
      );

      document.body.style.overflow = previousOverflow;
    };
  }, [isFullscreen, images.length]);

  // Estado sem fotografias.
  if (images.length === 0) {
    return (
      <div className="flex aspect-video items-center justify-center rounded-2xl bg-slate-900 text-slate-400">
        <p>Este imóvel ainda não tem fotografias.</p>
      </div>
    );
  }

  return (
    <section
      className="w-full space-y-4"
      aria-label={`Fotografias do imóvel ${property.title}`}
    >
      {/* Imagem principal */}
      <div className="relative aspect-video overflow-hidden rounded-2xl bg-slate-900">
        <button
          type="button"
          onClick={() => setIsFullscreen(true)}
          aria-label={`Ampliar fotografia ${currentIndex + 1}`}
          className="h-full w-full"
        >
          <img
            src={selectedImage.mediaUrl}
            alt={`${property.title} — fotografia ${
              currentIndex + 1
            }`}
            className="h-full w-full object-contain"
          />
        </button>

        {/* Navegação */}
        {images.length > 1 && (
          <>
            <button
              type="button"
              onClick={previousImage}
              aria-label="Fotografia anterior"
              className="absolute left-4 top-1/2 flex h-11 w-11 -translate-y-1/2 items-center justify-center rounded-full bg-black/70 text-2xl text-white hover:bg-orange-500"
            >
              ‹
            </button>

            <button
              type="button"
              onClick={nextImage}
              aria-label="Fotografia seguinte"
              className="absolute right-4 top-1/2 flex h-11 w-11 -translate-y-1/2 items-center justify-center rounded-full bg-black/70 text-2xl text-white hover:bg-orange-500"
            >
              ›
            </button>
          </>
        )}

        {/* Contador */}
        <span className="absolute bottom-4 right-4 rounded-lg bg-black/70 px-3 py-1.5 text-xs text-white">
          {currentIndex + 1} / {images.length}
        </span>
      </div>

      {/* Miniaturas */}
      <div
        className="flex gap-3 overflow-x-auto pb-2"
        aria-label="Selecionar fotografia"
      >
        {images.map((image, index) => (
          <button
            key={image.mediaId}
            type="button"
            onClick={() => setSelectedIndex(index)}
            aria-label={`Selecionar fotografia ${index + 1}`}
            aria-pressed={currentIndex === index}
            className={`h-20 w-28 shrink-0 overflow-hidden rounded-lg border-2 transition-all ${
              currentIndex === index
                ? "border-orange-500 opacity-100"
                : "border-transparent opacity-60 hover:opacity-100"
            }`}
          >
            <img
              src={image.mediaUrl}
              alt={`Miniatura ${index + 1}`}
              loading="lazy"
              className="h-full w-full object-cover"
            />
          </button>
        ))}
      </div>

      {/* Visualizador ampliado */}
      {isFullscreen && (
        <div
          role="dialog"
          aria-modal="true"
          aria-label={`Fotografia ampliada de ${property.title}`}
          className="fixed inset-0 z-50 flex flex-col items-center justify-center bg-black/95 p-4"
        >
          <button
            type="button"
            onClick={() => setIsFullscreen(false)}
            aria-label="Fechar fotografia ampliada"
            className="absolute right-5 top-5 z-10 rounded-full bg-white/15 px-4 py-2 text-white hover:bg-orange-500"
          >
            Fechar ×
          </button>

          <div className="relative flex w-full max-w-6xl flex-1 items-center justify-center overflow-hidden">
            <img
              src={selectedImage.mediaUrl}
              alt={`${property.title} — fotografia ${
                currentIndex + 1
              }`}
              className="max-h-[80vh] max-w-full object-contain"
            />

            {images.length > 1 && (
              <>
                <button
                  type="button"
                  onClick={previousImage}
                  aria-label="Fotografia anterior"
                  className="absolute left-2 rounded-full bg-black/70 px-4 py-2 text-3xl text-white hover:bg-orange-500"
                >
                  ‹
                </button>

                <button
                  type="button"
                  onClick={nextImage}
                  aria-label="Fotografia seguinte"
                  className="absolute right-2 rounded-full bg-black/70 px-4 py-2 text-3xl text-white hover:bg-orange-500"
                >
                  ›
                </button>
              </>
            )}
          </div>

          <p className="py-3 text-sm text-slate-300">
            {currentIndex + 1} de {images.length} fotografias
          </p>
        </div>
      )}
    </section>
  );
}
