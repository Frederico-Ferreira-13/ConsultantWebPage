import {
  STATUS_LABELS,
  STATUS_STYLES,
  DEFAULT_STATUS_STYLE,
} from "../../constants/evaluationStatus";

import {
  isEvaluationStatus,
} from "../../utils/evaluationGuards";

// ==========================================
// PROPS
// ==========================================

interface EvaluationStatusBadgeProps {
  status: string;
}

// ==========================================
// COMPONENTE
// ==========================================

/**
 * Apresenta visualmente o estado
 * de um pedido de avaliação.
 *
 * Não altera o estado da avaliação.
 * Apenas recebe e apresenta o valor.
 */
export default function EvaluationStatusBadge({
  status,
}: EvaluationStatusBadgeProps) {
  const validStatus = isEvaluationStatus(status);

  const style = validStatus
    ? STATUS_STYLES[status]
    : DEFAULT_STATUS_STYLE;

  const label = validStatus
    ? STATUS_LABELS[status]
    : status;

  return (
    <span
      className={`rounded-full border px-2.5 py-1 text-[10px] font-semibold ${style}`}
    >
      {label}
    </span>
  );
}