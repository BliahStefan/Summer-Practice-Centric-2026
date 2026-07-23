import { CommonModule } from '@angular/common';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { map, switchMap, tap } from 'rxjs';
import { RecipeService } from '../../services/recipe.service';
import { AuthService } from '../../services/auth.service';
import { Recipe } from '../../models/recipe.interface';
import { MatDialog } from '@angular/material/dialog';
import { Popup } from '../popup/popup';
import { PhotoService } from '../../services/photo.service';
import { RecipeIngredient } from '../../models/recipe.ingredient.interface';
import { ErrorDialog } from '../../shared/error-dialog/error-dialog';
import { DeletePopup } from './delete-popup/delete-popup';

@Component({
  selector: 'app-recipe-details',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatIconModule],
  templateUrl: './recipe-details.component.html',
  styleUrl: './recipe-details.component.scss',
})
export class RecipeDetailsComponent {
  protected readonly recipe$;
  protected isPopupOpen = false;
  protected isDragging = false;
  private currentRecipeId: string = '';
  protected servings: number = 0;
  protected ingredients?: RecipeIngredient[];

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly recipeService: RecipeService,
    private readonly authService: AuthService,
    private readonly photoService: PhotoService,
    private readonly dialog: MatDialog,
    private readonly errorDialog: MatDialog,
    private readonly deleteDialog: MatDialog,
  ) {
    this.recipe$ = this.route.params.pipe(
      map((params) => `${params['id']}`),
      switchMap((id) => this.recipeService.getRecipeById(id)),
      tap((recipe) => {
        if (recipe) {
          this.currentRecipeId = recipe.id;
          this.servings = recipe.servings;
          this.ingredients = recipe.recipeIngredients;
        }
      }),
    );
  }

  isAdmin(): boolean {
    return this.authService.user()?.role === 'Admin';
  }

  currentUserId(): string | undefined {
    return this.authService.user()?.id;
  }

  addPhoto(): void {
    this.isPopupOpen = true;
  }

  closePopup(): void {
    this.isPopupOpen = false;
    this.isDragging = false;
  }
  onDragOver(event: DragEvent): void {
    event.preventDefault();
    this.isDragging = true;
  }

  onDragLeave(event: DragEvent): void {
    event.preventDefault();
    this.isDragging = false;
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.isDragging = false;

    if (event.dataTransfer?.files && event.dataTransfer.files.length > 0) {
      const file = event.dataTransfer.files[0];
      this.handleFile(file);
    }
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files.length > 0) {
      const file = input.files[0];
      this.handleFile(file);
    }
  }

  private handleFile(file: File): void {
    if (!this.photoService.isValidImage(file)) {
      alert('The selected file is not a valid image or exceeds the 10MB limit.');
      return;
    }

    if (this.currentRecipeId) {
      this.uploadPhoto(file);
    }
  }

  private uploadPhoto(file: File): void {
    let extension = file.name.split('.')[1];

    if (extension !== 'png' && extension !== 'jpg' && extension != 'jpeg') {
      this.openErrorPopup({
        title: 'Invalid Image Extension',
        description: 'Accepted image formats png,jpg and jpeg',
      });
      return;
    }

    let fileSize = file.size;
    if (fileSize > 5242880) {
      this.openErrorPopup({
        title: 'Invalid Image Size',
        description: 'Image size must be under 5 MB',
      });
      return;
    }

    this.photoService.uploadPhoto(file, this.currentRecipeId).subscribe({
      next: (response) => {
        console.log('Image uploaded successfully:', response);
        this.isPopupOpen = false;
        window.location.reload();
      },
      error: (err: any) => {
        console.error('Failed to upload image:', err);
      },
    });
  }

  goToEditRecipe(id: string): void {
    this.router.navigate(['edit-recipe', id]);
  }

  onDeleteRecipe(recipeId: string) {
    this.deleteDialog.open(DeletePopup, {
      data: {
        title: 'Recipe Deletion',
        description: 'Are you sure you want to delete this recipe?',
        onYesClick: () => {
          this.deleteRecipe(recipeId);
          this.deleteDialog.closeAll();
          this.errorDialog.open(ErrorDialog, {
            data: { title: "Recipe deleted", description: "" },
            width: '500px',
            maxHeight: '80vh',
          });
        },
      },
      width: '500px',
      maxHeight: '80vh',
    });
  }

  deleteRecipe(recipeId: string) {
    this.recipeService.deleteRecipe(recipeId).subscribe({
      next: (isDeleted) => {
        this.router.navigate(['recipes']);
      },
      error: (err) => {
        console.error('Delete failed', err);
      },
    });
  }

  onDeletePhoto(photoId: string) {
    this.deleteDialog.open(DeletePopup, {
      data: {
        title: 'Photo Deletion',
        description: 'Are you sure you want to delete this photo?',
        onYesClick: () => {
          this.deletePhoto(photoId);
        },
      },
      width: '500px',
      maxHeight: '80vh',
    });
  }

  deletePhoto(photoId: string) {
    this.photoService.deletePhoto(photoId).subscribe({
      next: (isDeleted) => {
        this.reloadPage();
      },
      error: (err) => {
        console.error('Delete failed', err);
      },
    });
  }

  reloadPage() {
    window.location.reload();
  }

  openIngredientsPopup(recipe: any): void {
    this.dialog.open(Popup, {
      data: { recipe },
      width: '500px',
      maxHeight: '80vh',
    });
  }

  openErrorPopup(message: { title: string; description: string }): void {
    this.errorDialog.open(ErrorDialog, {
      data: message,
      width: '500px',
      maxHeight: '80vh',
    });
  }

  backToRecipes(): void {
    this.router.navigate(['recipes']);
  }

  //scale servings part

  lessServings() {
    if (this.servings > 1) this.servings--;
  }

  moreServings() {
    this.servings++;
  }
}
