import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Ingredient } from '../models/ingredient.interface';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class IngredientService {
    private readonly apiUrl = `${environment.apiUrl}/api/Ingredient`;

    constructor(private readonly http: HttpClient) {}

    getAllIngredients(){
      return this.http.get<Ingredient[]>(this.apiUrl);
    }

}