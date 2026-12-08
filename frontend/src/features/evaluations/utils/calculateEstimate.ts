import {
  PRICE_RANGES,
  CONDITION_MULTIPLIER,
} from "../constants/marketStudyConstants";

import type {
  MarketStudyForm,
  MarketEstimate,
} from "../types/evaluation";

export function calculateEstimate(
  form: MarketStudyForm
): MarketEstimate | null {
  if (
    !form.type ||
    !form.typology ||
    !form.condition
  ) {
    return null;
  }

  const area = Number(form.area);

  if (
    !Number.isFinite(area) ||
    area < 10 ||
    area > 2000
  ) {
    return null;
  }

  const range =
    PRICE_RANGES[form.type][form.typology];

  const multiplier =
    CONDITION_MULTIPLIER[form.condition];

  const areaFactor = Math.max(
    0.7,
    Math.min(1.3, area / 100)
  );

  const low =
    range[0] * multiplier * areaFactor;

  const high =
    range[1] * multiplier * areaFactor;

  return {
    low,
    mid: (low + high) / 2,
    high,
  };
}