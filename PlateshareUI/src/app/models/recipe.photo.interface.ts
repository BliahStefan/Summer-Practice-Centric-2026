import { User } from "./user.interface";

export interface RecipePhoto{
    id:string;
    user:User;
    recipeId:string;
    imgPath:string;
}