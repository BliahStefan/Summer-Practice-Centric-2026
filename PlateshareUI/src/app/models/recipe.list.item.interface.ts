export interface RecipeListItem {
  id: string;
  recipeName: string;
  difficulty: string;
  category: string;
  instructions: string;
  prepTime: number;
  cookTime: number;
  servings: number;
  createdAt: string;
  photoUrl: string;
  user:{id:string,username:string};
}
