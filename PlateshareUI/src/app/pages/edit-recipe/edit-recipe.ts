

import { Component, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { map, switchMap, tap, Observable } from 'rxjs';
import { RecipeService } from '../../services/recipe.service';
import { CommonModule } from '@angular/common';
import { Category, categoryNameToNumber } from '../../shared/enums/category.enum';
import { Difficulty, difficultyNameToNumber } from '../../shared/enums/difficulty.enum';
import { Measurement, measurementNameToNumber } from '../../shared/enums/measurment.interface';
import { RecipeIngredient } from '../../models/recipe.ingredient.interface';
import { IngredientSearch } from '../ingredient-search/ingredient-search';
import { EditRecipeRequest } from '../../models/edit-recipe-request.interface';
import { FormControl, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { maxLengthValidator, minLengthValidator, minMinutes, minServings, mustSelectOption } from '../../shared/validators/validators';

@Component({
  selector: 'app-edit-recipe',
  imports: [CommonModule, IngredientSearch, ReactiveFormsModule],
  templateUrl: './edit-recipe.html',
  styleUrl: './edit-recipe.scss',
})
export class EditRecipe {
  protected readonly recipe$: Observable<any>;

  protected readonly categories = Object.values(Category).filter(k => isNaN(Number(k)));
  protected readonly difficulties = Object.values(Difficulty).filter(k => isNaN(Number(k)));
  protected readonly unitOptions = Object.keys(Measurement).filter(k => isNaN(Number(k)));
  protected readonly errorMessage = signal<string[] | null>(null);  

  protected readonly editRecipeForm = new FormGroup({
    recipeName: new FormControl('', { nonNullable: true, validators: [Validators.required, maxLengthValidator(30, 'Recipe title'), minLengthValidator(3, 'Recipe Title')] }),
    category: new FormControl('', { nonNullable: true, validators: [Validators.required, mustSelectOption('category')] }),
    difficulty: new FormControl('', { nonNullable: true, validators: [Validators.required, mustSelectOption('difficulty')] }),
    instructions: new FormControl('', { nonNullable: true, validators: [Validators.required, minLengthValidator(100, 'Instructions')] }),
    servings: new FormControl(0, { nonNullable: true, validators: [Validators.required, minServings(1, 'Servings')] }),
    cookTime: new FormControl(0, { nonNullable: true, validators: [Validators.required, minMinutes(1, 'Cook time')] }),
    prepTime: new FormControl(0, { nonNullable: true, validators: [Validators.required, minMinutes(1, 'Prep time')] })
  });

  protected selectedIngredients: RecipeIngredient[] = [];
  private originalIngredients: RecipeIngredient[] = [];
  private recipeId!: string;
  protected isSubmitting = false;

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
        tap((recipe: any) => {
          this.editRecipeForm.patchValue({
            recipeName: recipe.recipeName,
            category: recipe.category, 
            difficulty: recipe.difficulty,
            instructions: recipe.instructions,
            servings: recipe.servings,
            cookTime: recipe.cookTime,
            prepTime: recipe.prepTime
          });

          if (this.originalIngredients.length === 0 && recipe.recipeIngredients?.length > 0) {
            const normalized = recipe.recipeIngredients.map((ri: any) => ({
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

  get recipeName(): FormControl { return this.editRecipeForm.get('recipeName') as FormControl; }
  get category(): FormControl { return this.editRecipeForm.get('category') as FormControl; }
  get difficulty(): FormControl { return this.editRecipeForm.get('difficulty') as FormControl; }
  get instructions(): FormControl { return this.editRecipeForm.get('instructions') as FormControl; }
  get servings(): FormControl { return this.editRecipeForm.get('servings') as FormControl; }
  get cookTime(): FormControl { return this.editRecipeForm.get('cookTime') as FormControl; }
  get prepTime(): FormControl { return this.editRecipeForm.get('prepTime') as FormControl; }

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

  onSubmit(): void {
    this.editRecipeForm.markAllAsTouched();
    const localErrors: string[] = []; 

    if (this.selectedIngredients.length === 0) {
      localErrors.push("Please search and add at least one ingredient");
    }

    if (this.editRecipeForm.invalid) {
      localErrors.push("Please fill in all required basic information fields correctly");
    }

    if (localErrors.length > 0) {
      this.errorMessage.set(localErrors);
      window.scrollTo({ top: 0, behavior: 'smooth' });
      return;
    }

    this.errorMessage.set(null);
    this.isSubmitting = true;
    const formValues = this.editRecipeForm.getRawValue();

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
      recipeName: formValues.recipeName,
      category: categoryNameToNumber(formValues.category),
      difficulty: difficultyNameToNumber(formValues.difficulty),
      prepTime: formValues.prepTime,
      cookTime: formValues.cookTime,
      servings: formValues.servings,
      instructions: formValues.instructions,
      addedIngredients,
      removedIngredients
    };

    this.recipeService.updateRecipe(editRequest).subscribe({
      next: () => this.router.navigate(['/recipes', this.recipeId]),
      error: (err) => {
        this.isSubmitting = false;
        const message = err?.error?.error || "There was an error. Try again later"

        const messages = message
        .split('.')
        .map((m: string) => m.trim())
        .filter((m: string) => m.length > 0);

        this.errorMessage.set(messages);

        window.scrollTo({ top: 0, behavior: 'smooth' });
      }
    });
  }

  onCancel(id: String) : void {
    this.router.navigate(['/recipes',id]);
  }
  

}



