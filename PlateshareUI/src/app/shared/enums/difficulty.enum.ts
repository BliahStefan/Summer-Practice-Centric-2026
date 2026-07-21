export enum Difficulty{
    Easy = 0,
    Medium = 1,
    Hard = 2
}

export function difficultyNameToNumber(name: string): number {
  const value = Difficulty[name as keyof typeof Difficulty];
  return typeof value === 'number' ? value : 0;
}