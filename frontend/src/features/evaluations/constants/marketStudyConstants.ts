export const PROPERTY_TYPES = [
    "Apartamento",
    "Moradia",
    "Terreno",
    "Escritório / Comercial",
    "Outro",
] as const;

export const TYPOLOGIES = [
    "T0",
    "T1",
    "T2",
    "T3",
    "T4",
    "T5+",
] as const;

export const CONDITIONS = [
    "Novo / Em planta",
    "Excelente estado",
    "Bom estado",
    "Para recuperar",
] as const;

export const TIME_SLOTS = [
  "09:00",
  "10:00",
  "11:00",
  "14:00",
  "15:00",
  "16:00",
  "17:00",
] as const;

import type {
  PropertyType,
  Typology,
  PropertyCondition,
  PriceRange,
} from "../types/evaluation";

export const PRICE_RANGES: Record<
  PropertyType,
  Record<Typology, PriceRange>
> = {
  Apartamento: {
    T0: [80000, 140000],
    T1: [130000, 220000],
    T2: [180000, 320000],
    T3: [250000, 450000],
    T4: [350000, 600000],
    "T5+": [500000, 900000],
  },

  Moradia: {
    T0: [100000, 180000],
    T1: [160000, 280000],
    T2: [220000, 380000],
    T3: [300000, 550000],
    T4: [420000, 750000],
    "T5+": [600000, 1200000],
  },

  Terreno: {
    T0: [30000, 60000],
    T1: [40000, 80000],
    T2: [50000, 100000],
    T3: [60000, 120000],
    T4: [80000, 160000],
    "T5+": [100000, 250000],
  },

  "Escritório / Comercial": {
    T0: [50000, 100000],
    T1: [80000, 150000],
    T2: [120000, 220000],
    T3: [180000, 320000],
    T4: [250000, 450000],
    "T5+": [350000, 700000],
  },

  Outro: {
    T0: [60000, 120000],
    T1: [90000, 160000],
    T2: [140000, 260000],
    T3: [200000, 380000],
    T4: [280000, 500000],
    "T5+": [400000, 800000],
  },
};

export const CONDITION_MULTIPLIER: Record<
  PropertyCondition,
  number
> = {
  "Novo / Em planta": 1.15,
  "Excelente estado": 1.05,
  "Bom estado": 1,
  "Para recuperar": 0.82,
};