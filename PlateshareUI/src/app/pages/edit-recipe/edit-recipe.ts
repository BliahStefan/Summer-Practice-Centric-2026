

import { Component, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { map, switchMap, tap } from 'rxjs';
import { RecipeService } from '../../services/recipe.service';
import { CommonModule } from '@angular/common';
import { Category, categoryNameToNumber } from '../../shared/enums/category.enum';
import { Difficulty, difficultyNameToNumber } from '../../shared/enums/difficulty.enum';
import { Measurement, measurementNameToNumber } from '../../shared/enums/measurment.interface';
import { RecipeIngredient } from '../../models/recipe.ingredient.interface';
import { IngredientSearch } from '../ingredient-search/ingredient-search';
import { EditRecipeRequest } from '../../models/edit-recipe-request.interface';

@Component({
  selector: 'app-edit-recipe',
  imports: [CommonModule, IngredientSearch],
  templateUrl: './edit-recipe.html',
  styleUrl: './edit-recipe.scss',
})
export class EditRecipe {
  protected readonly recipe$;

  protected readonly categories = Object.values(Category).filter(k => isNaN(Number(k)));
  protected readonly difficulties = Object.values(Difficulty).filter(k => isNaN(Number(k)));
  protected readonly unitOptions = Object.keys(Measurement).filter(k => isNaN(Number(k)));
  protected readonly errorMessage = signal<string | null>(null);  

  protected selectedIngredients: RecipeIngredient[] = [];
  private originalIngredients: RecipeIngredient[] = [];
  private recipeId!: string;

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly recipeService: RecipeService
  ) {
    this.recipe$ = this.route.params.pipe(
      map(params => `${params['id']}`),
      switchMap(id => {
        this.recipeId = id;
        return this.recipeService.getRecipeById(id);
      }),
      tap(recipe => {
        if (this.originalIngredients.length === 0 && recipe.recipeIngredients.length > 0) {
          // Backend-ul trimite measurementUnit ca string (ex: "Gram") — convertim la număr,
          // ca să fie consistent cu ce emite app-ingredient-search.
          const normalized = recipe.recipeIngredients.map(ri => ({
            ingredientId: ri.ingredientId,
            name: ri.name,
            quantity: ri.quantity,
            measurementUnit: measurementNameToNumber(ri.measurementUnit as unknown as string)
          }));

          this.originalIngredients = [...normalized];
          this.selectedIngredients = [...normalized];
        }
      })
    );
  }

  //check if the selected ingredient already exists in the recipe
  handleSelection(event: { id: string; name: string; quantity: number; unit: number }): void {
    const existingIndex = this.selectedIngredients.findIndex(i => i.ingredientId === event.id);

    if (existingIndex !== -1) {
      this.selectedIngredients[existingIndex] = {
        ingredientId: event.id,
        name: event.name,
        quantity: event.quantity,
        measurementUnit: event.unit
      };
      return;
    }

    this.selectedIngredients.push({
      ingredientId: event.id,
      name: event.name,
      quantity: event.quantity,
      measurementUnit: event.unit
    });
  }

  removeIngredient(index: number): void {
    this.selectedIngredients.splice(index, 1);
  }

  getUnitName(unit: number): string {
    return Measurement[unit] ?? 'Unknown';
  }

  onSubmit(event: Event): void {
    event.preventDefault();
  
    const form = event.target as HTMLFormElement;

    const recipeName = (form.querySelector('#recipeTitle') as HTMLInputElement).value;
    const categoryName = (form.querySelector('#category') as HTMLSelectElement).value;
    const difficultyName = (form.querySelector('#difficulty') as HTMLSelectElement).value;
    const prepTime = Number((form.querySelector('#prepTime') as HTMLInputElement).value);
    const cookTime = Number((form.querySelector('#cookTime') as HTMLInputElement).value);
    const servings = Number((form.querySelector('#servings') as HTMLInputElement).value);
    const instructions = (form.querySelector('#instructions') as HTMLTextAreaElement).value;

    const currentIds = this.selectedIngredients.map(i => i.ingredientId);
    const removedIngredients = this.originalIngredients
      .filter(orig => !currentIds.includes(orig.ingredientId))
      .map(orig => orig.ingredientId);

    const addedIngredients: EditRecipeRequest['addedIngredients'] = this.selectedIngredients.map(i => ({
      ingredientId: i.ingredientId,
      quantity: i.quantity,
      measurementUnit: i.measurementUnit
    }));

    const editRequest: EditRecipeRequest = {
      id: this.recipeId,
      recipeName,
      category: categoryNameToNumber(categoryName),
      difficulty: difficultyNameToNumber(difficultyName),
      prepTime,
      cookTime,
      servings,
      instructions,
      addedIngredients,
      removedIngredients
    };

    this.recipeService.updateRecipe(editRequest).subscribe({
      next: () => this.router.navigate(['/recipes', this.recipeId]),
      error: (err) => {
        const message = err?.error?.error || "A apărut o eroare. Încearcă din nou"

        const messages = message
        .split('.')
        .map((m: string) => m.trim())
        .filter((m: string) => m.length > 0);

        this.errorMessage.set(messages);
      }
    });
  }

  onCancel(id: String) : void {
    this.router.navigate(['/recipes',id]);
  }
  

}



