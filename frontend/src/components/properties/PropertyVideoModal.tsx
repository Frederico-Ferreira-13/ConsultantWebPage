import { useEffect, useRef } from "react";
import { Link } from "react-router-dom";

import type {
  PropertyVideoModalProps,
} from "../../types/property";

// Representa os formatos de vídeo suportados.
type VideoSource =
  | { type: "youtube"; id: string }
  | { type: "vimeo"; id: string }
  | { type: "direct"; url: string };

export function getVideoSource(
  videoUrl?: string | null
): VideoSource | null {
  if (!videoUrl?.trim()) return null;

  try {
    const url = new URL(videoUrl);

    const hostname = url.hostname.toLowerCase();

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
        id = url.pathname.split("/")[1] ?? null;
      } else if (url.pathname === "/watch") {
        id = url.searchParams.get("v");
      } else {
        const parts = url.pathname.split("/");
        if (["embed", "shorts", "live"].includes(parts[1])) {
          id = parts[2] ?? null;
        }
      }

      if (id && /^[A-Za-z0-9_-]{11}$/.test(id)) {
        return { type: "youtube", id };
      }
    }

    if (
      hostname === "vimeo.com" ||
      hostname === "www.vimeo.com" ||
      hostname === "player.vimeo.com"
    ) {
      const parts = url.pathname.split("/");
      const id = parts.find((part) => /^\d+$/.test(part));

      if (id) {
        return { type: "vimeo", id };
      }
    }

    // URLs diretos de vídeo, incluindo Cloudinary.
    // Só aceitamos protocolos HTTP/HTTPS.
    if (
      ["http:", "https:"].includes(url.protocol) &&
      (
        /\.(mp4|webm|ogg)$/i.test(url.pathname) ||
        url.pathname.includes("/video/upload/")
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

export function VideoModal({
  property,
  onClose,
}: PropertyVideoModalProps) {
  const closeButtonRef = useRef<HTMLButtonElement | null>(
    null
  );

  const dialogRef = useRef<HTMLDivElement | null>(null);

  const video = getVideoSource(property.videoUrl);

  useEffect(() => {
    const previousOverflow = document.body.style.overflow;
    const previousFocus = document.activeElement;

    document.body.style.overflow = "hidden";
    closeButtonRef.current?.focus();

    const handleKeyDown = (event: KeyboardEvent) => {
      if (event.key === "Escape") {
        onClose();
      }

      // Mantém a navegação por Tab dentro do modal.
      if (event.key === "Tab" && dialogRef.current) {
        const elements = Array.from(
          dialogRef.current.querySelectorAll<HTMLElement>(
            'a[href], button:not([disabled]), video[controls], iframe'
          )
        );

        const focusable = elements.filter(
          (element) => element.tabIndex !== -1
        );

        if (focusable.length === 0) return;

        const first = focusable[0];
        const last = focusable[focusable.length - 1];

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

    document.addEventListener("keydown", handleKeyDown);

    return () => {
      document.body.style.overflow = previousOverflow;
      document.removeEventListener(
        "keydown",
        handleKeyDown
      );

      if (previousFocus instanceof HTMLElement) {
        previousFocus.focus();
      }
    };
  }, [onClose]);

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/90 p-4"
      onMouseDown={(event) => {
        if (event.target === event.currentTarget) {
          onClose();
        }
      }}
    >
      <div
        ref={dialogRef}
        role="dialog"
        aria-modal="true"
        aria-labelledby="property-video-title"
        className="w-full max-w-5xl overflow-hidden rounded-2xl border border-white/10 bg-slate-950 shadow-2xl"
      >
        {/* Leitor multimédia */}
        <div className="relative aspect-video bg-black">
          {video?.type === "youtube" && (
            <iframe
              src={`https://www.youtube.com/embed/${video.id}?autoplay=1&rel=0`}
              title={`Vídeo do imóvel ${property.title}`}
              className="h-full w-full"
              allow="autoplay; encrypted-media; picture-in-picture; fullscreen"
              allowFullScreen
            />
          )}

          {video?.type === "vimeo" && (
            <iframe
              src={`https://player.vimeo.com/video/${video.id}?autoplay=1`}
              title={`Vídeo do imóvel ${property.title}`}
              className="h-full w-full"
              allow="autoplay; fullscreen; picture-in-picture"
              allowFullScreen
            />
          )}

          {video?.type === "direct" && (
            <video
              src={video.url}
              className="h-full w-full object-contain"
              controls
              autoPlay
              playsInline
            />
          )}

          {!video && (
            <div className="flex h-full items-center justify-center text-slate-400">
              Vídeo indisponível
            </div>
          )}

          {/* Fechar modal */}
          <button
            ref={closeButtonRef}
            type="button"
            onClick={onClose}
            aria-label="Fechar vídeo"
            className="absolute right-4 top-4 z-10 flex h-10 w-10 items-center justify-center rounded-full bg-black/75 text-white transition-colors hover:bg-orange-500"
          >
            <span aria-hidden="true" className="text-2xl">
              ×
            </span>
          </button>
        </div>

        {/* Informações */}
        <div className="flex flex-col gap-4 p-5 sm:flex-row sm:items-center sm:justify-between">
          <div>
            <h2
              id="property-video-title"
              className="text-xl font-bold text-white"
            >
              {property.title}
            </h2>

            <p className="mt-1 text-sm text-slate-400">
              {property.address?.city ?? "Imóvel"}
              {property.status
                ? ` · ${property.status}`
                : ""}
            </p>
          </div>

          <div className="flex flex-wrap gap-2">
            {property.externalSourceUrl && (
              <a
                href={property.externalSourceUrl}
                target="_blank"
                rel="noopener noreferrer"
                className="rounded-lg border border-white/30 px-4 py-2 text-sm font-semibold text-white hover:bg-white/10"
              >
                Ver na imobiliária
              </a>
            )}

            <Link
              to={`/imoveis/${property.realEstateId}`}
              onClick={onClose}
              className="rounded-lg bg-orange-500 px-4 py-2 text-sm font-semibold text-white hover:bg-orange-600"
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
