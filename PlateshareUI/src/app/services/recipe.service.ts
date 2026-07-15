import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Subject, tap } from 'rxjs';
import { Recipe } from '../models/recipe.interface';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class RecipeService {
  private readonly apiUrl = `${environment.apiUrl}/api/Recipe`;

  private readonly RecipesChanged = new Subject<void>();
  public readonly RecipesChanged$ = this.RecipesChanged.asObservable();

  constructor(private readonly http: HttpClient) {}

  getAllRecipes() {
    return this.http.get<Recipe[]>(this.apiUrl);
  }

  getRecipeById(id: string) {
    return this.http.get<Recipe>(`${this.apiUrl}/${id}`);
  }

  createRecipe(Recipe: Recipe) {
    return this.http.post<Recipe>(`${this.apiUrl}/upload`, Recipe, { withCredentials: true }).pipe(
      tap(() => this.RecipesChanged.next())
    );
  }

  updateRecipe(id: string, Recipe: Partial<Recipe>) {
    return this.http.put<Recipe>(`${this.apiUrl}/edit`, Recipe);
  }

  deleteRecipe(id: string) {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(
      tap(() => this.RecipesChanged.next())
    );
  }
}