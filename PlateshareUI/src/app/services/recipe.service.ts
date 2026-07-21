import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map, Observable, Subject, tap } from 'rxjs';
import { Recipe } from '../models/recipe.interface';
import { environment } from '../../environments/environment.development';
import { RecipeListItem } from '../models/recipe.list.item.interface';
import { EditRecipeRequest } from '../models/edit-recipe-request.interface';
import { PagedResult } from '../models/pagedResult.interface';
import { RecipeQuery } from '../models/recipeRequest.interface';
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
    return this.http.get<{"items":PhotoCardInterface[]}>(`${this.apiUrl}?$select=id,recipeName,photoUrl&$top=10&$orderBy=createdAt desc`);
  }

  getRecipeIds(){
    return this.http.get<{"items":{Id:string}[]}>(`${this.apiUrl}?$select=id&top=100`);
  }

  getRecipeCategories(){
    return this.http.get<{"items":{Category:string}[]}>(`${this.apiUrl}?$select=Category`);
  }

  getRecipeDates(days:number){
    const daysAgo = new Date();
    daysAgo.setDate(daysAgo.getDate() - days);

    const isoString = daysAgo.toISOString();

    return this.http.get<{"items":{CreatedAt:string}[]}>(`${this.apiUrl}?$select=CreatedAt&$filter=CreatedAt ge ${isoString}&$orderBy=CreatedAt asc`);
  }

  getRecipeById(id: string) {
    return this.http.get<Recipe>(`${this.apiUrl}/${id}`);
  }

  createRecipe(Recipe: Recipe) {
    return this.http.post<Recipe>(`${this.apiUrl}/upload`, Recipe, { withCredentials: true }).pipe(
      tap(() => this.RecipesChanged.next())
    );
  }

  updateRecipe(editedRecipe: EditRecipeRequest) {
    return this.http.put<Recipe>(`${this.apiUrl}/edit`, editedRecipe).pipe(
    tap(() => this.RecipesChanged.next())
  );
  }

  deleteRecipe(id: string) {
    return this.http.delete<boolean>(`${this.apiUrl}/delete/${id}`).pipe(
      tap(() => this.RecipesChanged.next())
    );
  }

//  getRecipesSlice(skip: number, top: number): Observable<PagedResult<RecipeListItem>> {
//   const url = `${this.apiUrl}/paged?skip=${skip}&top=${top}`;
//   return this.http.get<PagedResult<RecipeListItem>>(url);
// }

private readonly sortMap = new Map<string, string>([
  ['newest', 'createdAt desc'],
  ['name', 'recipeName asc'],
  ['quickest', 'cookTime asc'],
]);

getRecipesFiltered(query: RecipeQuery): Observable<PagedResult<RecipeListItem>> {
  const cond: string[] = [];

  //search
  if (query.search && query.search.trim() !== '') {
    const tmp = query.search.trim().replace(/'/g, "''");
    if (query.searchBy === 'author') {
      cond.push(`contains(User/Username, '${tmp}')`);
    } else {
      cond.push(`contains(recipeName, '${tmp}')`);
    }
  }

  // category
  if (query.category && query.category.trim() !== '') {
    const tmp = query.category.trim().replace(/'/g, "''");
    cond.push(`category eq '${tmp}'`);
  }

  // difficulty
  if (query.difficulty && query.difficulty.trim() !== '') {
    const tmp = query.difficulty.trim().replace(/'/g, "''");
    cond.push(`difficulty eq '${tmp}'`);
  }

  // totalTime
  if (query.totalTime && query.totalTime !== '') {
    const timeConditions: Record<string, string> = {
      under15: 'CookTime add PrepTime lt 15',
      '15to30': 'CookTime add PrepTime ge 15 and CookTime add PrepTime lt 30',
      '30to60': 'CookTime add PrepTime ge 30 and CookTime add PrepTime lt 60',
      '60to90': 'CookTime add PrepTime ge 60 and CookTime add PrepTime lt 90',
      '90to120': 'CookTime add PrepTime ge 90 and CookTime add PrepTime lt 120',
      over120: 'CookTime add PrepTime ge 120'
    };
    const timeCond = timeConditions[query.totalTime];
    if (timeCond) {
      cond.push(`(${timeCond})`);
    }
  }

  // sortBy
  const orderMap: Record<string, string> = {
    newest: 'createdAt desc',
    name: 'recipeName asc',
    quickest: 'cookTime asc'
  };
  const orderBy = orderMap[query.sortBy ?? 'newest'] ?? 'createdAt desc';


  //build parameters
  let params = new HttpParams();
  if (cond.length > 0) {
    params = params.set('$filter', cond.join(' and '));
  }
  params = params.set('$orderby', orderBy);
  params = params.set('$skip', query.skip.toString());
  params = params.set('$top', query.top.toString());
  params = params.set('$count', 'true');

  return this.http.get<any>(this.apiUrl, { params }).pipe(
    map(response => ({
  items: response.items ?? [],
  total: response.total ?? 0
    }))
  );
}

}