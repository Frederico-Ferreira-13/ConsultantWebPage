
import type {
  LeadFilter,
  LeadStatus,
  LeadScope,
} from "../types/lead";

export const STATUS_OPTIONS: LeadStatus[] = [
  "New",
  "InContact",
  "Closed",
];

export const STATUS_LABELS: Record<LeadStatus, string> = {
  New: "Novo",
  InContact: "Em contacto",
  Closed: "Fechado",
};

export const FILTER_OPTIONS: LeadFilter[] = [
  "Todos",
  ...STATUS_OPTIONS,
];

export const SCOPE_OPTIONS: {
  value: LeadScope;
  label: string;
}[] = [
  { value: "all", label: "Todas" },
  { value: "mine", label: "Minhas" },
  { value: "team", label: "Equipa" },
];

export const STATUS_STYLES: Record<
  LeadStatus,
  string
> = {
  New:
    "border-blue-500/25 bg-blue-500/10 text-blue-400",

  InContact:
    "border-accent/30 bg-accent/10 text-accent",

  Closed:
    "border-emerald-500/25 bg-emerald-500/10 text-emerald-400",
};

export const DEFAULT_STATUS_STYLE =
  "border-white/15 bg-white/5 text-surface/60";
