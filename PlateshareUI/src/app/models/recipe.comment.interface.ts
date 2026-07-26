export interface RecipeComment{
    id:string;
    user:{id:string,username:string}
    content:string;
    createdAt:string;
    updatedAt:string;
}