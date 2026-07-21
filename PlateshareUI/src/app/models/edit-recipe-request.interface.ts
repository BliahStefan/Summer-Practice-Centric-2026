// models/edit-recipe-request.interface.ts
import { AddIngredient } from './add-ingredient.interface';

export interface EditRecipeRequest {
  id: string;
  recipeName: string;
  difficulty: number;
  instructions: string;
  category: number;
  prepTime: number;
  servings: number;
  cookTime: number;
  addedIngredients: AddIngredient[];
  removedIngredients: string[];
}