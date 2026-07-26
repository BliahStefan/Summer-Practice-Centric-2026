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
    return this.http.get<{"items":RecipeListItem[]}>(`${this.apiUrl}?$top=10&$orderBy=createdAt desc`);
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

  private readonly sortMap = new Map<string, string>([
    ['newest', 'createdAt desc'],
    ['name', 'recipeName asc'],
    ['quickest', 'cookTime asc'],
  ]);

  private readonly timeMap = new Map<string, string>([
    ['under15', 'CookTime add PrepTime lt 15'],
    ['15to30', 'CookTime add PrepTime ge 15 and CookTime add PrepTime lt 30'],
    ['30to60', 'CookTime add PrepTime ge 30 and CookTime add PrepTime lt 60'],
    ['60to90', 'CookTime add PrepTime ge 60 and CookTime add PrepTime lt 90'],
    ['90to120', 'CookTime add PrepTime ge 90 and CookTime add PrepTime lt 120'],
    ['over120', 'CookTime add PrepTime ge 120'],
  ]);

  getRecipesFiltered(query: RecipeQuery): Observable<PagedResult<RecipeListItem>> {
    const params = this.buildParams(query);

    return this.http.get<any>(this.apiUrl, { params }).pipe(
      map(response => this.toPagedResult(response))
    );
  }

  private buildParams(query: RecipeQuery): HttpParams {
    const filter = this.buildFilter(query);

    let params = new HttpParams();
    if (filter) {
      params = params.set('$filter', filter);
    }
    params = params.set('$orderby', this.buildOrderBy(query.sortBy));
    params = params.set('$skip', query.skip.toString());
    params = params.set('$top', query.top.toString());
    params = params.set('$count', 'true');

    return params;
  }

  private buildFilter(query: RecipeQuery): string {
    const conditions = [
      this.containsCondition(this.searchField(query.searchBy), query.search),
      this.equalsCondition('User/Username', query.username),
      this.equalsCondition('category', query.category),
      this.equalsCondition('difficulty', query.difficulty),
      this.mappedCondition(this.timeMap, query.totalTime),
    ];

    return conditions.filter(Boolean).join(' and ');
  }

  private buildOrderBy(sortBy?: string): string {
    return this.sortMap.get(sortBy ?? 'newest') ?? 'createdAt desc';
  }

  private searchField(searchBy?: string): string {
    return searchBy === 'author' ? 'User/Username' : 'recipeName';
  }

  private containsCondition(field: string, value?: string): string {
    if (!this.isFilled(value)) {
      return '';
    }
    return `contains(${field}, '${this.escape(value!)}')`;
  }

  private equalsCondition(field: string, value?: string): string {
    if (!this.isFilled(value)) {
      return '';
    }
    return `${field} eq '${this.escape(value!)}'`;
  }

  private mappedCondition(map: Map<string, string>, key?: string): string {
    if (!this.isFilled(key)) {
      return '';
    }
    const condition = map.get(key!);
    return condition ? `(${condition})` : '';
  }

  private isFilled(value?: string): boolean {
    return !!value && value.trim() !== '';
  }

  private escape(value: string): string {
    return value.trim().replace(/'/g, "''");
  }

  private toPagedResult(response: any): PagedResult<RecipeListItem> {
    return {
      items: response.items ?? [],
      total: response.total ?? 0
    };
  }

}