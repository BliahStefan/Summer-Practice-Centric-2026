export enum Category {
  Breakfast = 0,
  Lunch = 1,
  Dinner = 2,
  Dessert = 3,
  Snack = 4,
  Appetizer = 5,
  Beverage = 6
}

export function categoryNameToNumber(name: string): number {
  const value = Category[name as keyof typeof Category];
  return typeof value === 'number' ? value : 0;
}