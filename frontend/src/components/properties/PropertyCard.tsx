
import { useEffect, useRef, useState } from "react";
import { Link } from "react-router-dom";

import type { PropertyCardProps } from "../../types/property";

import {
  VideoModal,
  getVideoSource,
} from "./PropertyVideoModal";

// Mantém compatibilidade com os componentes
// que ainda importam VideoModal de PropertyCard.
export { VideoModal } from "./PropertyVideoModal";

/**
 * Formata o preço de acordo com a moeda
 * associada ao imóvel.
 */
function formatPrice(
  amount?: number | null,
  currency: string = "EUR"
): string {
  if (amount == null) {
    return "Preço sob consulta";
  }

  return new Intl.NumberFormat("pt-PT", {
    style: "currency",
    currency,
    maximumFractionDigits: 0,
  }).format(amount);
}

export default function PropertyCard({
  property,
  featured = false,
}: PropertyCardProps) {
  // Controla o destaque do cartão.
  const [isHovered, setIsHovered] =
    useState<boolean>(false);

  // Controla a apresentação do modal.
  const [showModal, setShowModal] =
    useState<boolean>(false);

  // Temporizador para iniciar o preview
  // apenas após 400 ms de hover.
  const hoverTimer = useRef<
    ReturnType<typeof setTimeout> | null
  >(null);

  // Referência ao elemento HTML de vídeo.
  const videoRef = useRef<
    HTMLVideoElement | null
  >(null);

  // Identifica a origem do vídeo.
  const videoSource = getVideoSource(
    property.videoUrl
  );

  // Verifica se o imóvel possui um vídeo válido.
  const hasVideo = videoSource !== null;

  // Endereço da página de detalhes do imóvel.
  const detailsUrl =
    `/imoveis/${property.realEstateId}`;

  /**
   * Inicia o efeito hover.
   *
   * Quando existe um vídeo, aguarda
   * 400 ms antes de iniciar o preview.
   */
  const handleMouseEnter = (): void => {
    if (hoverTimer.current !== null) {
      clearTimeout(hoverTimer.current);
    }

    if (!hasVideo) {
      setIsHovered(true);
      return;
    }

    hoverTimer.current = setTimeout(() => {
      setIsHovered(true);
      hoverTimer.current = null;
    }, 400);
  };

  /**
   * Termina o preview quando o rato
   * abandona o cartão.
   */
  const handleMouseLeave = (): void => {
    if (hoverTimer.current !== null) {
      clearTimeout(hoverTimer.current);
      hoverTimer.current = null;
    }

    setIsHovered(false);

    // Interrompe um vídeo direto em reprodução.
    if (videoRef.current) {
      videoRef.current.pause();
      videoRef.current.currentTime = 0;
    }
  };

  /**
   * Abre o modal apenas quando existe
   * um vídeo reconhecido.
   */
  const openVideo = (): void => {
    if (!hasVideo) {
      return;
    }

    setShowModal(true);
  };

  /**
   * Fecha o modal de vídeo.
   */
  const closeVideo = (): void => {
    setShowModal(false);
  };

  /**
   * Remove o temporizador quando
   * o componente é desmontado.
   */
  useEffect(() => {
    return () => {
      if (hoverTimer.current !== null) {
        clearTimeout(hoverTimer.current);
      }
    };
  }, []);

  return (
    <>
      <article
        className={`group relative transition-all duration-300 ${
          isHovered
            ? "z-20 scale-105"
            : "z-10"
        } ${
          featured
            ? "col-span-2 row-span-2"
            : ""
        }`}
        onMouseEnter={handleMouseEnter}
        onMouseLeave={handleMouseLeave}
      >
        {/* CARTÃO PRINCIPAL */}
        <div
          className={`overflow-hidden rounded-xl border bg-background transition-all duration-300 ${
            isHovered
              ? "border-accent/50 shadow-2xl shadow-primary/20"
              : "border-primary/10 shadow-sm"
          }`}
        >
          {/* =====================================
              IMAGEM E PRÉ-VISUALIZAÇÃO
             ===================================== */}

          <div
            className={`relative overflow-hidden bg-surface ${
              featured
                ? "aspect-video"
                : "aspect-4/3"
            }`}
          >
            {/* IMAGEM DO IMÓVEL */}
            <img
              src={
                property.thumbnailUrl ||
                "https://images.unsplash.com/photo-1560518883-ce09059eeffa?auto=format&fit=crop&w=600&q=80"
              }
              alt={property.title}
              loading="lazy"
              className={`h-full w-full object-cover transition-all duration-500 ${
                isHovered && hasVideo
                  ? "opacity-0"
                  : "opacity-100 group-hover:scale-105"
              }`}
            />

            {/* VÍDEO DIRETO */}
            {isHovered &&
              videoSource?.type === "direct" && (
                <video
                  ref={videoRef}
                  src={videoSource.url}
                  className="absolute inset-0 h-full w-full object-cover"
                  autoPlay
                  muted
                  loop
                  playsInline
                  preload="metadata"
                  aria-label={`Pré-visualização de ${property.title}`}
                />
              )}

            {/* YOUTUBE */}
            {isHovered &&
              videoSource?.type === "youtube" && (
                <iframe
                  src={`https://www.youtube.com/embed/${videoSource.id}?autoplay=1&mute=1&controls=0&loop=1&playlist=${videoSource.id}&rel=0`}
                  title={`Pré-visualização de ${property.title}`}
                  className="absolute inset-0 h-full w-full"
                  allow="autoplay; encrypted-media"
                  tabIndex={-1}
                />
              )}

            {/* VIMEO */}
            {isHovered &&
              videoSource?.type === "vimeo" && (
                <iframe
                  src={`https://player.vimeo.com/video/${videoSource.id}?autoplay=1&muted=1&background=1`}
                  title={`Pré-visualização de ${property.title}`}
                  className="absolute inset-0 h-full w-full"
                  allow="autoplay"
                  tabIndex={-1}
                />
              )}

            {/* ESTADO DO IMÓVEL */}
            {property.status && (
              <span className="absolute top-3 left-3 z-20 rounded-lg bg-primary/90 px-2.5 py-1 text-[10px] font-semibold text-white shadow-sm backdrop-blur-md">
                {property.status}
              </span>
            )}

            {/* BOTÃO DE VÍDEO OU LINK */}
            {hasVideo ? (
              <button
                type="button"
                onClick={openVideo}
                aria-label={`Reproduzir vídeo de ${property.title}`}
                className="absolute inset-0 z-10 flex cursor-pointer items-end justify-end p-3"
              >
                <span className="flex h-10 w-10 items-center justify-center rounded-full bg-primary/80 text-white shadow-lg transition-all duration-300 hover:scale-110 hover:bg-accent">
                  <svg
                    className="ml-0.5 h-4 w-4 fill-current"
                    viewBox="0 0 24 24"
                    aria-hidden="true"
                  >
                    <path d="M8 5v14l11-7z" />
                  </svg>
                </span>
              </button>
            ) : (
              <Link
                to={detailsUrl}
                aria-label={`Ver detalhes de ${property.title}`}
                className="absolute inset-0 z-10"
              />
            )}

            {/* LINK PARA IMOBILIÁRIA EXTERNA */}
            {property.externalSourceUrl && (
              <a
                href={property.externalSourceUrl}
                target="_blank"
                rel="noopener noreferrer"
                title="Ver anúncio no site da imobiliária"
                className="absolute bottom-3 left-3 z-20 rounded-lg bg-primary/85 px-3 py-2 text-xs font-medium text-white shadow-md transition-colors hover:bg-accent"
              >
                Ver na imobiliária
              </a>
            )}
          </div>

          {/* =====================================
              INFORMAÇÃO DO IMÓVEL
             ===================================== */}

          <div
            className={`space-y-2 p-4 transition-colors duration-300 ${
              isHovered
                ? "bg-surface/50"
                : "bg-background"
            }`}
          >
            {/* NOME DO IMÓVEL */}
            <Link
              to={detailsUrl}
              className="block text-sm leading-snug font-semibold text-primary transition-colors hover:text-accent"
            >
              <h3 className="line-clamp-2">
                {property.title}
              </h3>
            </Link>

            {/* LOCALIZAÇÃO */}
            {property.address?.city && (
              <p className="flex items-center gap-1 text-xs text-primary/60">
                <svg
                  className="h-3 w-3 shrink-0 text-accent"
                  fill="none"
                  stroke="currentColor"
                  viewBox="0 0 24 24"
                  aria-hidden="true"
                >
                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth="2"
                    d="M17.657 16.657L13.414 20.9a2 2 0 01-2.827 0l-4.244-4.243a8 8 0 1111.314 0z"
                  />

                  <path
                    strokeLinecap="round"
                    strokeLinejoin="round"
                    strokeWidth="2"
                    d="M15 11a3 3 0 11-6 0 3 3 0 016 0z"
                  />
                </svg>

                {property.address.city}
              </p>
            )}

            {/* PREÇO */}
            <p className="text-base font-bold text-accent">
              {formatPrice(
                property.price?.amount,
                property.price?.currency
              )}
            </p>

            {/* LINK PARA OS DETALHES */}
            <Link
              to={detailsUrl}
              className="inline-flex items-center gap-1 text-xs font-medium text-primary/70 transition-colors hover:text-accent"
            >
              Ver detalhes do imóvel

              <svg
                className="h-3 w-3"
                fill="none"
                stroke="currentColor"
                viewBox="0 0 24 24"
                aria-hidden="true"
              >
                <path
                  strokeLinecap="round"
                  strokeLinejoin="round"
                  strokeWidth="2"
                  d="M5 12h14m-6-6 6 6-6 6"
                />
              </svg>
            </Link>
          </div>
        </div>
      </article>

      {/* =====================================
          MODAL DE VÍDEO
         ===================================== */}

      {showModal && hasVideo && (
        <VideoModal
          property={property}
          onClose={closeVideo}
        />
      )}
    </>
  );
}