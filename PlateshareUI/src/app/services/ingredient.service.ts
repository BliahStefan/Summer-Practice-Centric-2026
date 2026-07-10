import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Ingredient } from '../models/ingredient.interface';

@Injectable({
  providedIn: 'root'
})
export class IngredientService {
    private readonly apiUrl = 'https://localhost:7294/api/Ingredient'

    constructor(private readonly http: HttpClient) {}

    getAllIngredients(){
      return this.http.get<Ingredient[]>(this.apiUrl);
    }

}