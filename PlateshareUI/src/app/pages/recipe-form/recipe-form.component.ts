import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Recipe } from '../../models/recipe.interface';
import { RecipeService } from '../../services/recipe.service';
import { PhotoService } from '../../services/photo.service';
import { Category } from '../../shared/enums/category.enum';
import { Difficulty } from '../../shared/enums/difficulty.enum';
import { IngredientSearch } from "../ingredient-search/ingredient-search";
import { RecipeCard } from "../../shared/recipe-card/recipe-card";
import { Measurement } from '../../shared/enums/measurment.interface';

@Component({
  selector: 'app-recipe-form',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    IngredientSearch,
    RecipeCard,
  ],
  templateUrl: './recipe-form.component.html',
  styleUrl: './recipe-form.component.scss'
})
export class RecipeFormComponent {

  protected readonly categoryOptions = Object.values(Category).filter(key => isNaN(Number(key)));
  protected readonly difficultyOptions = Object.values(Difficulty).filter(key => isNaN(Number(key)));

  protected selectedIngredients: { ingredientId: string; name: string; quantity: number;unit:number }[] = [];

  protected imagePreview: string | null = null;
  protected imageFile: File | null = null;
  protected isDragging = false;
  protected isSubmitting = false;

  protected readonly recipeForm = new FormGroup({
    recipeName: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    category: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    difficulty: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    instructions: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    servings: new FormControl(0, { nonNullable: true, validators: [Validators.required, Validators.min(1)] }),
    cookTime: new FormControl(0, { nonNullable: true, validators: [Validators.required, Validators.min(10)] }),
    prepTime: new FormControl(0, { nonNullable: true, validators: [Validators.required, Validators.min(10)] })
  });

  constructor(
    private readonly recipeService: RecipeService,
    private readonly photoService: PhotoService,
    private readonly router: Router
  ) {}

  get recipeName(): FormControl { return this.recipeForm.get('recipeName') as FormControl; }
  get category(): FormControl { return this.recipeForm.get('category') as FormControl; }
  get difficulty(): FormControl { return this.recipeForm.get('difficulty') as FormControl; }
  get instructions(): FormControl { return this.recipeForm.get('instructions') as FormControl; }
  get servings(): FormControl { return this.recipeForm.get('servings') as FormControl; }
  get cookTime(): FormControl { return this.recipeForm.get('cookTime') as FormControl; }
  get prepTime(): FormControl { return this.recipeForm.get('prepTime') as FormControl; }

  get totalTime(): number {
    return (+this.prepTime.value || 0) + (+this.cookTime.value || 0);
  }

  handleSelection(eventData: { id: string; name: string; quantity: number,unit:number }) {
    const existing = this.selectedIngredients.find(i => i.ingredientId === eventData.id);
    if (existing) {
      existing.quantity = eventData.quantity;
      return;
    }
    this.selectedIngredients.push({
      ingredientId: eventData.id,
      name: eventData.name,
      quantity: eventData.quantity,
      unit:eventData.unit
    });
  }

  removeIngredient(index: number): void {
    this.selectedIngredients.splice(index, 1);
  }

  onImageSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (file) this.handleImage(file);
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    this.isDragging = true;
  }

  onDragLeave(): void {
    this.isDragging = false;
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDragging = false;
    const file = event.dataTransfer?.files?.[0];
    if (file) this.handleImage(file);
  }

  private handleImage(file: File): void {
    if (!this.photoService.isValidImage(file)) {
      console.warn('Invalid image (type or size).');
      return;
    }
    this.imageFile = file;
    this.photoService.readAsDataUrl(file).subscribe(dataUrl => this.imagePreview = dataUrl);
  }

  onCancel(): void {
    this.router.navigate(['/recipes']);
  }

  protected onSubmit(): void {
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
      recipeIngredients: this.selectedIngredients.map(i => ({
        ingredientId: i.ingredientId,
        quantity: i.quantity,
        unit:i.unit
      }))
    };

    this.recipeService.createRecipe(recipe as unknown as Recipe).subscribe(created => {
      if (this.imageFile) {
        this.photoService.uploadPhoto(this.imageFile, created.id).subscribe();
      }
      this.router.navigate(['/recipes', created.id]);
    });
  }

  getUnitName(id:number):string{
    return Measurement[id]
  }
}