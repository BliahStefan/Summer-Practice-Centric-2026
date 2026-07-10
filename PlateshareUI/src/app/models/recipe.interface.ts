import {RecipeIngredient } from "./recipe.ingredient.interface";
import { RecipePhoto } from "./recipe.photo.interface";
import { User } from "./user.interface";

export interface Recipe {
  id: string;
  user:User;
  recipeName:string;
  difficulty:string;
  category:string;
  instructions:string;
  prepTime:Number;
  servings:Number;
  cookTime:Number;
  createdAt:string;
  photos:RecipePhoto[]
  recipeIngredients:RecipeIngredient[]
}