export enum Measurement{
    None = 0,

    Gram,
    Kilogram,
    Ounce,
    Pound,

    Milliliter,
    Liter,
    Teaspoon,
    Tablespoon,
    Cup,
    Pint,
    Quart,
    Gallon,

    Count,

    Pinch,
    Dash,
    Drop,
    Handful,
    Bunch,
    Sprig,
    ToTaste
}

export function measurementNameToNumber(name: string): number {
  const value = Measurement[name as keyof typeof Measurement];
  return typeof value === 'number' ? value : 0;
}