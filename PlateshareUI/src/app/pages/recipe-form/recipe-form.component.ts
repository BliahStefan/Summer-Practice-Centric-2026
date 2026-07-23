import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ImageCropperComponent, ImageCroppedEvent, LoadedImage } from 'ngx-image-cropper';
import { Recipe } from '../../models/recipe.interface';
import { RecipeService } from '../../services/recipe.service';
import { PhotoService } from '../../services/photo.service';
import { Category } from '../../shared/enums/category.enum';
import { Difficulty } from '../../shared/enums/difficulty.enum';
import { IngredientSearch } from "../ingredient-search/ingredient-search";
import { RecipeCard } from "../../shared/recipe-card/recipe-card";
import { Measurement } from '../../shared/enums/measurment.interface';
import {
  minMinutes,
  minServings,
  minLengthValidator,
  mustSelectOption,
  maxLengthValidator
} from '../../shared/validators/validators';
import { RecipeIngredient } from '../../models/recipe.ingredient.interface';

@Component({
  selector: 'app-recipe-form',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    IngredientSearch,
    RecipeCard,
    ImageCropperComponent,
  ],
  templateUrl: './recipe-form.component.html',
  styleUrl: './recipe-form.component.scss'
})
export class RecipeFormComponent {

  protected readonly categoryOptions = Object.values(Category).filter(key => isNaN(Number(key)));
  protected readonly difficultyOptions = Object.values(Difficulty).filter(key => isNaN(Number(key)));

  protected readonly errorMessage = signal<string[] | null>(null);  

  protected selectedIngredients: RecipeIngredient[] = [];

  protected imagePreview: string | null = null;
  protected imageFile: File | null = null;
  protected isDragging = false;
  protected isSubmitting = false;

  protected imageError: string | null = null;
  private readonly allowedImageTypes = ['image/png', 'image/jpeg', 'image/jpg', 'image/webp'];
  private readonly maxImageSizeMB = 5;

  protected imageChangedEvent: Event | null = null;
  protected showCropper = false;
  protected rotation = 0;
  protected scale = 1;
  protected transform = {};
  private croppedBlob: Blob | null = null;

  protected readonly recipeForm = new FormGroup({
    recipeName: new FormControl('', { nonNullable: true, validators: [Validators.required, maxLengthValidator(30, 'Recipe title'), minLengthValidator(3, 'Recipe Title')] }),
    category: new FormControl('', { nonNullable: true, validators: [mustSelectOption('category')] }),
    difficulty: new FormControl('', { nonNullable: true, validators: [mustSelectOption('difficulty')] }),
    instructions: new FormControl('', { nonNullable: true, validators: [Validators.required, minLengthValidator(100, 'Instructions')] }),
    servings: new FormControl(0, { nonNullable: true, validators: [Validators.required, minServings(1, 'Servings')] }),
    cookTime: new FormControl(0, { nonNullable: true, validators: [Validators.required, minMinutes(1, 'Cook time')] }),
    prepTime: new FormControl(0, { nonNullable: true, validators: [Validators.required, minMinutes(1, 'Prep time')] })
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

  handleSelection(eventData: { id: string; name: string; quantity: number, unit: number }) {
    const existing = this.selectedIngredients.find(i => i.ingredientId === eventData.id);
    if (existing) {
      existing.quantity = eventData.quantity;
      existing.measurementUnit = eventData.unit;
      return;
    }
    this.selectedIngredients.push({
      ingredientId: eventData.id,
      name: eventData.name,
      quantity: eventData.quantity,
      measurementUnit: eventData.unit
    });
  }

  removeIngredient(index: number): void {
    this.selectedIngredients.splice(index, 1);
  }

  private validateImage(file: File): boolean {
    this.imageError = null;

    if (!this.allowedImageTypes.includes(file.type)) {
      this.imageError = 'Invalid format. Only PNG, JPG or WEBP allowed.';
      return false;
    }

    const sizeMB = file.size / (1024 * 1024);
    if (sizeMB > this.maxImageSizeMB) {
      this.imageError = `Image too large (${sizeMB.toFixed(1)}MB). Max ${this.maxImageSizeMB}MB.`;
      return false;
    }

    return true;
  }

  onImageSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (!file) return;
    if (!this.validateImage(file)) {
      return;
    }
    this.imageChangedEvent = event;
    this.showCropper = true;
    this.rotation = 0;
    this.scale = 1;
    this.transform = {};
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
    if (!file) return;
    if (!this.validateImage(file)) {
      return;
    }
    const dataTransfer = new DataTransfer();
    dataTransfer.items.add(file);
    const input = document.createElement('input');
    input.type = 'file';
    input.files = dataTransfer.files;
    const fakeEvent = { target: input } as unknown as Event;

    this.imageChangedEvent = fakeEvent;
    this.showCropper = true;
    this.rotation = 0;
    this.scale = 1;
    this.transform = {};
  }

  imageCropped(event: ImageCroppedEvent): void {
    this.croppedBlob = event.blob ?? null;
    if (event.objectUrl) {
      this.imagePreview = event.objectUrl;
    } else if (event.base64) {
      this.imagePreview = event.base64;
    }
  }

  imageLoaded(_image: LoadedImage): void {
  }

  loadImageFailed(): void {
    console.warn('Failed to load image.');
    this.showCropper = false;
  }

  rotateLeft(): void {
    this.rotation -= 15;
    this.updateTransform();
  }

  rotateRight(): void {
    this.rotation += 15;
    this.updateTransform();
  }

  zoomIn(): void {
    this.scale += 0.1;
    this.updateTransform();
  }

  zoomOut(): void {
    this.scale = Math.max(0.1, this.scale - 0.1);
    this.updateTransform();
  }

  private updateTransform(): void {
    this.transform = {
      rotate: this.rotation,
      scale: this.scale
    };
  }

  confirmCrop(): void {
    if (this.croppedBlob) {
      this.imageFile = new File([this.croppedBlob], 'recipe-image.png', { type: this.croppedBlob.type || 'image/png' });
    }
    this.showCropper = false;
  }

  cancelCrop(): void {
    this.showCropper = false;
    this.imageChangedEvent = null;
    this.imagePreview = null;
    this.imageFile = null;
    this.croppedBlob = null;
    this.imageError = null;
  }

  onCancel(): void {
    this.router.navigate(['/recipes']);
  }

  protected onSubmit(): void {
    if (!this.imageFile) {
      this.imageError = 'Please add a recipe photo.';
    }

    if (this.recipeForm.invalid || this.selectedIngredients.length === 0 || !this.imageFile) {
      this.recipeForm.markAllAsTouched();

      window.scrollTo({ top: 0, behavior: 'smooth' });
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
        measurementUnit: i.measurementUnit
      }))
    };

    this.recipeService.createRecipe(recipe as unknown as Recipe).subscribe({
      next: (created) => {

        if (this.imageFile) {
          this.photoService.uploadPhoto(this.imageFile, created.id).subscribe();
        }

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