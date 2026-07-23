interface PhotoCardInterface{
    id: string;
    recipeName: string;
    instructions: string;
    prepTime: number;
    cookTime: number;
    servings: number;
    createdAt: string;
    photoUrl: string;
    user:{id:string,username:string};
}