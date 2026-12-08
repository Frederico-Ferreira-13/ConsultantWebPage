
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
  /**
   * Seleciona apenas os media do tipo imagem.
   * A fotografia principal aparece em primeiro.
   */
  const images = useMemo<PropertyMedia[]>(() => {
    return (property.media ?? [])
      .filter(
        (item) =>
          item.mediaType.toLowerCase() === "image" &&
          Boolean(item.mediaUrl?.trim())
      )
      .sort(
        (a, b) =>
          Number(b.isMain) - Number(a.isMain)
      );
  }, [property.media]);

  // Índice da fotografia selecionada.
  const [selectedIndex, setSelectedIndex] =
    useState<number>(0);

  // Controla o visualizador ampliado.
  const [isFullscreen, setIsFullscreen] =
    useState<boolean>(false);

  /**
   * Sempre que o imóvel muda,
   * regressa à primeira fotografia.
   */
  useEffect(() => {
    setSelectedIndex(0);
    setIsFullscreen(false);
  }, [property.realEstateId]);

  // Impede índices fora da coleção.
  const currentIndex = Math.min(
    selectedIndex,
    Math.max(images.length - 1, 0)
  );

  // Fotografia selecionada.
  const selectedImage = images[currentIndex];

  /**
   * Avança para a fotografia seguinte.
   * Regressa à primeira no final.
   */
  const nextImage = (): void => {
    if (images.length === 0) return;

    setSelectedIndex(
      (current) =>
        (current + 1) % images.length
    );
  };

  /**
   * Regressa à fotografia anterior.
   */
  const previousImage = (): void => {
    if (images.length === 0) return;

    setSelectedIndex(
      (current) =>
        (current - 1 + images.length) %
        images.length
    );
  };

  /**
   * Permite navegar com o teclado
   * enquanto o visualizador está aberto.
   *
   * Escape: fechar
   * ArrowRight: fotografia seguinte
   * ArrowLeft: fotografia anterior
   *
   * Bloqueia o scroll da página.
   */
  useEffect(() => {
    if (!isFullscreen) return;

    const handleKeyDown = (
      event: KeyboardEvent
    ): void => {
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

    const previousOverflow =
      document.body.style.overflow;

    document.body.style.overflow = "hidden";

    document.addEventListener(
      "keydown",
      handleKeyDown
    );

    return () => {
      document.removeEventListener(
        "keydown",
        handleKeyDown
      );

      document.body.style.overflow =
        previousOverflow;
    };
  }, [isFullscreen, images.length]);

  // ==========================================
  // ESTADO SEM FOTOGRAFIAS
  // ==========================================

  if (images.length === 0) {
    return (
      <div className="flex aspect-video items-center justify-center rounded-2xl border border-primary/10 bg-surface/50 px-6 text-center text-primary/60">
        <p className="text-sm">
          Este imóvel ainda não tem fotografias.
        </p>
      </div>
    );
  }

  return (
    <section
      className="w-full space-y-4"
      aria-label={`Fotografias do imóvel ${property.title}`}
    >
      {/* =====================================
          IMAGEM PRINCIPAL
         ===================================== */}

      <div className="relative aspect-video overflow-hidden rounded-2xl border border-primary/10 bg-primary shadow-sm">

        {/* FOTOGRAFIA SELECIONADA */}
        <button
          type="button"
          onClick={() => setIsFullscreen(true)}
          aria-label={`Ampliar fotografia ${currentIndex + 1}`}
          className="h-full w-full cursor-zoom-in"
        >
          <img
            src={selectedImage.mediaUrl}
            alt={`${property.title} — fotografia ${
              currentIndex + 1
            }`}
            className="h-full w-full object-contain"
          />
        </button>

        {/* =====================================
            NAVEGAÇÃO
           ===================================== */}

        {images.length > 1 && (
          <>
            {/* FOTOGRAFIA ANTERIOR */}
            <button
              type="button"
              onClick={previousImage}
              aria-label="Fotografia anterior"
              className="absolute top-1/2 left-4 flex h-11 w-11 -translate-y-1/2 items-center justify-center rounded-full border border-white/20 bg-primary/80 text-2xl text-white shadow-lg backdrop-blur-sm transition-all duration-300 hover:scale-110 hover:bg-accent focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
            >
              ‹
            </button>

            {/* FOTOGRAFIA SEGUINTE */}
            <button
              type="button"
              onClick={nextImage}
              aria-label="Fotografia seguinte"
              className="absolute top-1/2 right-4 flex h-11 w-11 -translate-y-1/2 items-center justify-center rounded-full border border-white/20 bg-primary/80 text-2xl text-white shadow-lg backdrop-blur-sm transition-all duration-300 hover:scale-110 hover:bg-accent focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
            >
              ›
            </button>
          </>
        )}

        {/* CONTADOR */}
        <span className="absolute right-4 bottom-4 rounded-lg border border-white/10 bg-primary/85 px-3 py-1.5 text-xs font-medium text-white shadow-md backdrop-blur-sm">
          {currentIndex + 1} / {images.length}
        </span>
      </div>

      {/* =====================================
          MINIATURAS
         ===================================== */}

      <div
        className="flex gap-3 overflow-x-auto pb-2"
        aria-label="Selecionar fotografia"
      >
        {images.map((image, index) => (
          <button
            key={image.mediaId}
            type="button"
            onClick={() =>
              setSelectedIndex(index)
            }
            aria-label={`Selecionar fotografia ${index + 1}`}
            aria-pressed={currentIndex === index}
            className={`h-20 w-28 shrink-0 overflow-hidden rounded-lg border-2 bg-surface transition-all duration-300 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent ${
              currentIndex === index
                ? "border-accent opacity-100 shadow-md shadow-accent/15"
                : "border-primary/10 opacity-60 hover:border-accent/50 hover:opacity-100"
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

      {/* =====================================
          VISUALIZADOR AMPLIADO
         ===================================== */}

      {isFullscreen && (
        <div
          role="dialog"
          aria-modal="true"
          aria-label={`Fotografia ampliada de ${property.title}`}
          className="fixed inset-0 z-50 flex flex-col items-center justify-center bg-primary/98 p-4"
        >
          {/* FECHAR VISUALIZADOR */}
          <button
            type="button"
            onClick={() =>
              setIsFullscreen(false)
            }
            aria-label="Fechar fotografia ampliada"
            className="absolute top-5 right-5 z-10 rounded-full border border-white/20 bg-white/10 px-4 py-2 text-sm font-medium text-white transition-all duration-300 hover:bg-accent focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
          >
            Fechar ×
          </button>

          {/* FOTOGRAFIA AMPLIADA */}
          <div className="relative flex w-full max-w-6xl flex-1 items-center justify-center overflow-hidden">
            <img
              src={selectedImage.mediaUrl}
              alt={`${property.title} — fotografia ${
                currentIndex + 1
              }`}
              className="max-h-[80vh] max-w-full object-contain"
            />

            {/* NAVEGAÇÃO EM ECRÃ INTEIRO */}
            {images.length > 1 && (
              <>
                <button
                  type="button"
                  onClick={previousImage}
                  aria-label="Fotografia anterior"
                  className="absolute left-2 rounded-full border border-white/20 bg-primary/80 px-4 py-2 text-3xl text-white shadow-lg transition-all duration-300 hover:bg-accent focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
                >
                  ‹
                </button>

                <button
                  type="button"
                  onClick={nextImage}
                  aria-label="Fotografia seguinte"
                  className="absolute right-2 rounded-full border border-white/20 bg-primary/80 px-4 py-2 text-3xl text-white shadow-lg transition-all duration-300 hover:bg-accent focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
                >
                  ›
                </button>
              </>
            )}
          </div>

          {/* CONTADOR DO VISUALIZADOR */}
          <p className="py-3 text-sm text-surface">
            <span className="font-semibold text-accent">
              {currentIndex + 1}
            </span>{" "}
            de {images.length} fotografias
          </p>
        </div>
      )}
    </section>
  );
}