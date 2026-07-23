import { CommonModule } from '@angular/common';
import { Component, ViewChild,signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ImageCropperComponent, ImageCroppedEvent, LoadedImage } from 'ngx-image-cropper';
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
      validators: [Validators.required, minLengthValidator(3, 'Recipe title')],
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
      validators: [Validators.required, minServings(1,'Servings')],
    }),
    cookTime: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, minMinutes(10, 'Cook time')],
    }),
    prepTime: new FormControl(0, {
      nonNullable: true,
      validators: [Validators.required, minMinutes(10, 'Prep time')],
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

    console.log('The current image is:', currentPreview);
    return currentPreview;
  }

  onCancel(): void {
    this.router.navigate(['/recipes']);
  }

  protected onSubmit(): void {
    if (this.recipeForm.invalid || this.selectedIngredients.length === 0) {
      this.recipeForm.markAllAsTouched();
      return;
    }

    if (this.recipeForm.invalid || this.selectedIngredients.length === 0) {
      this.recipeForm.markAllAsTouched();
      return;
    }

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
      .subscribe((created) => {
        this.router.navigate(['/recipes', created.id]);
      });
  }

  getUnitName(id: number): string {
    return Measurement[id];
  }
}
