import {
  DEFAULT_STATUS_STYLE,
  STATUS_STYLES,
} from "../constants/leadStatus";

import { isLeadStatus } from "../utils/leadGuard";

interface LeadStatusBadgeProps {
  status: string;
}

export default function LeadStatusBadge({
  status,
}: LeadStatusBadgeProps) {
  const style = isLeadStatus(status)
    ? STATUS_STYLES[status]
    : DEFAULT_STATUS_STYLE;

  return (
    <span
      className={`rounded-full border px-2.5 py-1 text-[10px] font-semibold ${style}`}
    >
      {status}
    </span>
  );
}
