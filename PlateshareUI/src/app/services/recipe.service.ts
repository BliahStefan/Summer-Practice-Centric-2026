import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Subject, tap } from 'rxjs';
import { Recipe } from '../models/recipe.interface';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root' 
})
export class RecipeService {
  // Base URL for the .NET RecipesController API.
  private readonly apiUrl = `${environment.apiUrl}/api/Recipe`;

  // Subject used to notify components that the Recipes list should be loaded again.
  private readonly RecipesChanged = new Subject<void>();

  // Expose the Subject as an Observable so components can listen, but cannot call next() directly.
  public readonly RecipesChanged$ = this.RecipesChanged.asObservable();

  constructor(private readonly http: HttpClient) {}

  // GET /api/Recipes - returns the full list of Recipes.
  getAllRecipes() {
    
    return this.http.get<Recipe[]>(this.apiUrl);
  }

  // GET /api/Recipes/:id - returns one Recipe by id.
  getRecipeById(id: string) {
    return this.http.get<Recipe>(`${this.apiUrl}/${id}`);
  }

  // POST /api/Recipes - creates a new Recipe, then tells the Recipes list to refresh.
  createRecipe(Recipe: Recipe) {
    return this.http.post<Recipe>(`${this.apiUrl}/upload`, Recipe).pipe(
      // tap lets us run extra code after the HTTP call succeeds without changing the response.
      tap(() => this.RecipesChanged.next())
    );
  }

  // PUT /api/Recipes/:id - updates an existing Recipe.
  updateRecipe(id: string, Recipe: Partial<Recipe>) {
    return this.http.put<Recipe>(`${this.apiUrl}/edit`, Recipe);
  }

  // DELETE /api/Recipes/:id - deletes a Recipe, then tells the Recipes list to refresh.
  deleteRecipe(id: string) {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(
      // After delete succeeds, emit an event so RecipesComponent can call getAllRecipes() again.
      tap(() => this.RecipesChanged.next())
    );
  }
}