import { useEffect, useRef } from "react";
import { Link } from "react-router-dom";

import type {
  PropertyVideoModalProps,
} from "../../types/property";

// ==========================================
// TIPOS
// ==========================================

/**
 * Representa os formatos de vídeo
 * suportados pela aplicação.
 */
type VideoSource =
  | { type: "youtube"; id: string }
  | { type: "vimeo"; id: string }
  | { type: "direct"; url: string };

// ==========================================
// IDENTIFICAÇÃO DA ORIGEM DO VÍDEO
// ==========================================

/**
 * Identifica a origem do vídeo a partir
 * do endereço recebido.
 *
 * Suporta:
 * - YouTube
 * - Vimeo
 * - Vídeos diretos
 * - Cloudinary
 *
 * Apenas aceita URLs válidos.
 */
export function getVideoSource(
  videoUrl?: string | null
): VideoSource | null {
  if (!videoUrl?.trim()) return null;

  try {
    const url = new URL(videoUrl);

    const hostname =
      url.hostname.toLowerCase();

    // ======================================
    // YOUTUBE
    // ======================================

    if (
      hostname === "youtube.com" ||
      hostname === "www.youtube.com" ||
      hostname === "m.youtube.com" ||
      hostname === "youtu.be" ||
      hostname === "www.youtu.be" ||
      hostname === "youtube-nocookie.com" ||
      hostname === "www.youtube-nocookie.com"
    ) {
      let id: string | null = null;

      if (
        hostname === "youtu.be" ||
        hostname === "www.youtu.be"
      ) {
        id =
          url.pathname.split("/")[1] ?? null;
      } else if (url.pathname === "/watch") {
        id = url.searchParams.get("v");
      } else {
        const parts =
          url.pathname.split("/");

        if (
          ["embed", "shorts", "live"].includes(
            parts[1]
          )
        ) {
          id = parts[2] ?? null;
        }
      }

      if (
        id &&
        /^[A-Za-z0-9_-]{11}$/.test(id)
      ) {
        return {
          type: "youtube",
          id,
        };
      }
    }

    // ======================================
    // VIMEO
    // ======================================

    if (
      hostname === "vimeo.com" ||
      hostname === "www.vimeo.com" ||
      hostname === "player.vimeo.com"
    ) {
      const parts =
        url.pathname.split("/");

      const id = parts.find((part) =>
        /^\d+$/.test(part)
      );

      if (id) {
        return {
          type: "vimeo",
          id,
        };
      }
    }

    // ======================================
    // VÍDEOS DIRETOS / CLOUDINARY
    // ======================================

    if (
      ["http:", "https:"].includes(
        url.protocol
      ) &&
      (
        /\.(mp4|webm|ogg)$/i.test(
          url.pathname
        ) ||
        url.pathname.includes(
          "/video/upload/"
        )
      )
    ) {
      return {
        type: "direct",
        url: url.toString(),
      };
    }
  } catch {
    return null;
  }

  return null;
}

// ==========================================
// MODAL DE VÍDEO
// ==========================================

/**
 * Apresenta o vídeo do imóvel num modal.
 *
 * Garante:
 * - Fecho através da tecla Escape.
 * - Navegação por teclado.
 * - Bloqueio do scroll da página.
 * - Reposição do foco ao fechar.
 */
export function VideoModal({
  property,
  onClose,
}: PropertyVideoModalProps) {
  const closeButtonRef =
    useRef<HTMLButtonElement | null>(
      null
    );

  const dialogRef =
    useRef<HTMLDivElement | null>(
      null
    );

  // Identifica a origem do vídeo.
  const video = getVideoSource(
    property.videoUrl
  );

  // ========================================
  // ACESSIBILIDADE E TECLADO
  // ========================================

  useEffect(() => {
    const previousOverflow =
      document.body.style.overflow;

    const previousFocus =
      document.activeElement;

    document.body.style.overflow =
      "hidden";

    closeButtonRef.current?.focus();

    const handleKeyDown = (
      event: KeyboardEvent
    ): void => {
      // Fecha o modal com Escape.
      if (event.key === "Escape") {
        onClose();
      }

      // Mantém a navegação por Tab
      // dentro do modal.
      if (
        event.key === "Tab" &&
        dialogRef.current
      ) {
        const elements = Array.from(
          dialogRef.current.querySelectorAll<HTMLElement>(
            'a[href], button:not([disabled]), video[controls], iframe'
          )
        );

        const focusable = elements.filter(
          (element) =>
            element.tabIndex !== -1
        );

        if (focusable.length === 0) {
          return;
        }

        const first = focusable[0];

        const last =
          focusable[
            focusable.length - 1
          ];

        if (
          event.shiftKey &&
          document.activeElement === first
        ) {
          event.preventDefault();
          last.focus();
        } else if (
          !event.shiftKey &&
          document.activeElement === last
        ) {
          event.preventDefault();
          first.focus();
        }
      }
    };

    document.addEventListener(
      "keydown",
      handleKeyDown
    );

    return () => {
      document.body.style.overflow =
        previousOverflow;

      document.removeEventListener(
        "keydown",
        handleKeyDown
      );

      if (
        previousFocus instanceof HTMLElement
      ) {
        previousFocus.focus();
      }
    };
  }, [onClose]);

  // ========================================
  // RENDERIZAÇÃO
  // ========================================

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-primary/95 p-4 backdrop-blur-sm"
      onMouseDown={(event) => {
        if (
          event.target ===
          event.currentTarget
        ) {
          onClose();
        }
      }}
    >
      {/* =====================================
          CONTENTOR DO MODAL
         ===================================== */}

      <div
        ref={dialogRef}
        role="dialog"
        aria-modal="true"
        aria-labelledby="property-video-title"
        className="w-full max-w-5xl overflow-hidden rounded-2xl border border-white/10 bg-primary shadow-2xl shadow-black/40"
      >
        {/* =====================================
            LEITOR MULTIMÉDIA
           ===================================== */}

        <div className="relative aspect-video bg-primary">

          {/* YOUTUBE */}
          {video?.type === "youtube" && (
            <iframe
              src={`https://www.youtube.com/embed/${video.id}?autoplay=1&rel=0`}
              title={`Vídeo do imóvel ${property.title}`}
              className="h-full w-full"
              allow="autoplay; encrypted-media; picture-in-picture; fullscreen"
              allowFullScreen
            />
          )}

          {/* VIMEO */}
          {video?.type === "vimeo" && (
            <iframe
              src={`https://player.vimeo.com/video/${video.id}?autoplay=1`}
              title={`Vídeo do imóvel ${property.title}`}
              className="h-full w-full"
              allow="autoplay; fullscreen; picture-in-picture"
              allowFullScreen
            />
          )}

          {/* VÍDEO DIRETO */}
          {video?.type === "direct" && (
            <video
              src={video.url}
              className="h-full w-full object-contain"
              controls
              autoPlay
              playsInline
            />
          )}

          {/* VÍDEO INDISPONÍVEL */}
          {!video && (
            <div className="flex h-full items-center justify-center text-surface/70">
              Vídeo indisponível
            </div>
          )}

          {/* =====================================
              FECHAR MODAL
             ===================================== */}

          <button
            ref={closeButtonRef}
            type="button"
            onClick={onClose}
            aria-label="Fechar vídeo"
            className="absolute top-4 right-4 z-10 flex h-10 w-10 items-center justify-center rounded-full border border-white/20 bg-primary/85 text-white shadow-lg transition-all duration-300 hover:scale-110 hover:bg-accent focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-accent"
          >
            <span
              aria-hidden="true"
              className="text-2xl"
            >
              ×
            </span>
          </button>
        </div>

        {/* =====================================
            INFORMAÇÕES DO IMÓVEL
           ===================================== */}

        <div className="flex flex-col gap-4 border-t border-white/10 p-5 sm:flex-row sm:items-center sm:justify-between">

          {/* TÍTULO E LOCALIZAÇÃO */}
          <div>
            <h2
              id="property-video-title"
              className="text-xl font-bold text-white"
            >
              {property.title}
            </h2>

            <p className="mt-1 text-sm text-surface/75">
              {property.address?.city ?? "Imóvel"}

              {property.status
                ? ` · ${property.status}`
                : ""}
            </p>
          </div>

          {/* AÇÕES */}
          <div className="flex flex-wrap gap-2">

            {/* ANÚNCIO EXTERNO */}
            {property.externalSourceUrl && (
              <a
                href={property.externalSourceUrl}
                target="_blank"
                rel="noopener noreferrer"
                className="rounded-lg border border-accent/50 px-4 py-2 text-sm font-semibold text-white transition-colors duration-300 hover:border-accent hover:bg-accent/20"
              >
                Ver na imobiliária
              </a>
            )}

            {/* DETALHES DO IMÓVEL */}
            <Link
              to={`/imoveis/${property.realEstateId}`}
              onClick={onClose}
              className="rounded-lg bg-accent px-4 py-2 text-sm font-semibold text-white shadow-md shadow-accent/10 transition-all duration-300 hover:bg-white hover:text-primary"
            >
              Ver detalhes do imóvel
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
}

export default VideoModal;