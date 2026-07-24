export interface RecipeComment{
    id:string;
    user:{id:string,username:string}
    content:string;
    createadAt:string;
    updatedAt:string;
}