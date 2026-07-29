import { CommonModule } from '@angular/common';
import { Component, ViewChild, signal } from '@angular/core';
import { FormControl, FormGroup, MaxLengthValidator, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Recipe } from '../../models/recipe.interface';
import { RecipeService } from '../../services/recipe.service';
import { PhotoService } from '../../services/photo.service';
import { Category } from '../../shared/enums/category.enum';
import { Difficulty } from '../../shared/enums/difficulty.enum';
import { IngredientSearch } from '../ingredient-search/ingredient-search';
import { RecipeCard } from '../../shared/recipe-card/recipe-card';
import { Measurement } from '../../shared/enums/measurment.interface';
import {
  minMinutes,
  minServings,
  minLengthValidator,
  mustSelectOption,
  maxLengthValidator,
} from '../../shared/validators/validators';
import { RecipeIngredient } from '../../models/recipe.ingredient.interface';
import { ImageEditor } from '../../shared/image-editor/image-editor';
import { of, switchMap } from 'rxjs';

@Component({
  selector: 'app-recipe-form',
  imports: [CommonModule, ReactiveFormsModule, IngredientSearch, RecipeCard, ImageEditor],
  templateUrl: './recipe-form.component.html',
  styleUrl: './recipe-form.component.scss',
})
export class RecipeFormComponent {
  protected readonly categoryOptions = Object.values(Category).filter((key) => isNaN(Number(key)));
  protected readonly difficultyOptions = Object.values(Difficulty).filter((key) =>
    isNaN(Number(key)),
  );

  protected readonly errorMessage = signal<string[] | null>(null);

  protected selectedIngredients: RecipeIngredient[] = [];

  protected isSubmitting = false;
  @ViewChild(ImageEditor) imageEditor!: ImageEditor;

  protected readonly recipeForm = new FormGroup({
    recipeName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, minLengthValidator(3, 'Recipe title'), maxLengthValidator(30, 'Recipe title')],
    }),
    category: new FormControl('', {
      nonNullable: true,
      validators: [mustSelectOption('category')],
    }),
    difficulty: new FormControl('', {
      nonNullable: true,
      validators: [mustSelectOption('difficulty')],
    }),
    instructions: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, minLengthValidator(100, 'Instructions')],
    }),
    servings: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, minServings(1, 'Servings')],
    }),
    cookTime: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, minMinutes(1, 'Cook time')],
    }),
    prepTime: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, minMinutes(1, 'Prep time')],
    }),
  });

  constructor(
    private readonly recipeService: RecipeService,
    private readonly photoService: PhotoService,
    private readonly router: Router,
  ) {}

  get recipeName(): FormControl {
    return this.recipeForm.get('recipeName') as FormControl;
  }
  get category(): FormControl {
    return this.recipeForm.get('category') as FormControl;
  }
  get difficulty(): FormControl {
    return this.recipeForm.get('difficulty') as FormControl;
  }
  get instructions(): FormControl {
    return this.recipeForm.get('instructions') as FormControl;
  }
  get servings(): FormControl {
    return this.recipeForm.get('servings') as FormControl;
  }
  get cookTime(): FormControl {
    return this.recipeForm.get('cookTime') as FormControl;
  }
  get prepTime(): FormControl {
    return this.recipeForm.get('prepTime') as FormControl;
  }

  get totalTime(): number {
    return (+this.prepTime.value || 0) + (+this.cookTime.value || 0);
  }

  handleSelection(eventData: { id: string; name: string; quantity: number; unit: number }) {
    const existing = this.selectedIngredients.find((i) => i.ingredientId === eventData.id);
    if (existing) {
      existing.quantity = eventData.quantity;
      existing.measurementUnit = eventData.unit;
      return;
    }
    this.selectedIngredients.push({
      ingredientId: eventData.id,
      name: eventData.name,
      quantity: eventData.quantity,
      measurementUnit: eventData.unit,
    });
  }

  removeIngredient(index: number): void {
    this.selectedIngredients.splice(index, 1);
  }

  imagePreview() {
    if (!this.imageEditor) {
      return null;
    }

    const currentPreview = this.imageEditor.imagePreview();
    if (!currentPreview) return null;

    return currentPreview;
  }

  onCancel(): void {
    this.router.navigate(['/recipes']);
  }

  protected onSubmit(): void {
    this.recipeForm.markAllAsTouched();
    const localErrors: string[] = []; 

    if (!this.imageEditor.hasImage()) {
      this.imageEditor.flagNoImage();
      localErrors.push("A recipe photo is required");
    } else if (!this.imageEditor.isImageLoaded()) {
      this.imageEditor.flagNotConfirmed();
      localErrors.push("Please confirm the uploaded photo");
    }

    if (this.selectedIngredients.length === 0) {
      localErrors.push("Please search and add at least one ingredient");
    }

    if (this.recipeForm.invalid) {
      localErrors.push("Please fill in all required basic information fields correctly");
    }

    if (localErrors.length > 0) {
      this.errorMessage.set(localErrors);
      window.scrollTo({ top: 0, behavior: 'smooth' });
      return;
    }

    this.errorMessage.set(null);
    this.isSubmitting = true;
    const raw = this.recipeForm.getRawValue();

    const recipe = {
      recipeName: raw.recipeName,
      instructions: raw.instructions,
      servings: raw.servings,
      cookTime: raw.cookTime,
      prepTime: raw.prepTime,
      category: Category[raw.category as keyof typeof Category],
      difficulty: Difficulty[raw.difficulty as keyof typeof Difficulty],
      recipeIngredients: this.selectedIngredients.map((i) => ({
        ingredientId: i.ingredientId,
        quantity: i.quantity,
        measurementUnit: i.measurementUnit,
      })),
    };

    this.recipeService
      .createRecipe(recipe as unknown as Recipe)
      .pipe(
        switchMap((created) => {
          const upload$ = this.imageEditor.uploadPhoto(created.id);

          return upload$ ? upload$.pipe(switchMap(() => of(created))) : of(created);
        }),
      )
      .subscribe({
        next: (created) => {
          this.router.navigate(['/recipes', created.id]);
        },
        error: (err) => {
          this.isSubmitting = false;
          
          const message = err?.error?.error || "There was an error. Try again later";


          const messages = message
            .split('.')
            .map((m: string) => m.trim())
            .filter((m: string) => m.length > 0);

          this.errorMessage.set(messages);

          window.scrollTo({ top: 0, behavior: 'smooth' });
        }
      });
  }

  getUnitName(id: number): string {
    return Measurement[id];
  }
}