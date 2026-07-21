export interface RecipeQuery {
  search?: string;       
  searchBy?: string;     
  category?: string;
  difficulty?: string;
  totalTime?: string;    
  sortBy?: string;
  skip: number;
  top: number;
}