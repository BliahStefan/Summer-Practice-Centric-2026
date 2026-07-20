import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map, Observable, Subject, tap } from 'rxjs';
import { Recipe } from '../models/recipe.interface';
import { environment } from '../../environments/environment.development';
import { RecipeListItem } from '../models/recipe.list.item.interface';
import { PagedResult } from '../models/pagedResult.interface';
@Injectable({
  providedIn: 'root'
})
export class RecipeService {
  private readonly apiUrl = `${environment.apiUrl}/api/Recipe`;

  private readonly RecipesChanged = new Subject<void>();
  public readonly RecipesChanged$ = this.RecipesChanged.asObservable();

  constructor(private readonly http: HttpClient) {}

  getAllRecipeListItems() {
    return this.http.get<RecipeListItem[]>(this.apiUrl);
  }

  getAllPhotoCards(){
    return this.http.get<PhotoCardInterface[]>(`${this.apiUrl}?$select=id,recipeName,photoUrl&$top=10&$orderBy=createdAt desc`);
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

 getRecipesSlice(skip: number, top: number): Observable<PagedResult<RecipeListItem>> {
  const url = `${this.apiUrl}/paged?skip=${skip}&top=${top}`;
  return this.http.get<PagedResult<RecipeListItem>>(url);
}
}