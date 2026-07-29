import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { BehaviorSubject, map, Observable, shareReplay, switchMap, tap } from 'rxjs';
import { RecipeService } from '../../services/recipe.service';
import { AuthService } from '../../services/auth.service';
import { MatDialog } from '@angular/material/dialog';
import { Popup } from '../popup/popup';
import { PhotoService } from '../../services/photo.service';
import { RecipeIngredient } from '../../models/recipe.ingredient.interface';
import { ErrorDialog } from '../../shared/error-dialog/error-dialog';
import { DeletePopup } from './delete-popup/delete-popup';
import { ImageEditorPopup } from './image-editor-popup/image-editor-popup';
import { RecipePhoto } from '../../models/recipe.photo.interface';
import { CommentAdd } from './comment-add/comment-add';
import { CommentPart } from './comment-part/comment-part';
import { RecipeComment } from '../../models/recipe.comment.interface';
import { CommentService } from '../../services/comment.service';
import { RouterLink } from '@angular/router';
import { environment } from '../../../environments/environment.development';

@Component({
  selector: 'app-recipe-details',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatIconModule,CommentPart,CommentAdd,RouterLink],
  templateUrl: './recipe-details.component.html',
  styleUrl: './recipe-details.component.scss',
})
export class RecipeDetailsComponent implements OnInit {
  protected readonly apiUrl = environment.apiUrl;

  protected recipe$;

  protected photos$?:Observable<RecipePhoto[]>;
  private refreshPhotos$ = new BehaviorSubject<void>(undefined);

  protected comments$?:Observable<RecipeComment[]>;
  private refreshComments$ = new BehaviorSubject<void>(undefined);

  protected isPopupOpen = false;
  protected isDragging = false;
  private currentRecipeId: string = '';
  protected servings: number = 0;
  protected ingredients?: RecipeIngredient[];

  ngOnInit(): void {
    this.photos$ = this.refreshPhotos$.pipe(
      switchMap(() => this.photoService.getRecipePhotos(this.currentRecipeId)),
      shareReplay(1) 
    );

    this.comments$ = this.refreshComments$.pipe(
      switchMap(() => this.commentService.getRecipeComments(this.currentRecipeId)),
      shareReplay(1)
    )

  }

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly recipeService: RecipeService,
    private readonly authService: AuthService,
    private readonly photoService: PhotoService,
    private readonly commentService:CommentService,
    private readonly dialog: MatDialog,
    private readonly errorDialog: MatDialog,
    private readonly deleteDialog: MatDialog,
    private readonly imageDialog:MatDialog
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
    if(this.currentRecipeId !== ''){
      this.imageDialog.open(ImageEditorPopup,{
        data:{
          recipeId:this.currentRecipeId,
          refresh:() => {
            this.refreshPhotos$.next();
          }
        },
        width: '500px',
        maxHeight: '80vh',
      });
    }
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
            width: '300px',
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
      width: '300px',
      maxHeight: '80vh',
    });
  }

  deletePhoto(photoId: string) {
    this.photoService.deletePhoto(photoId).subscribe({
      next: (isDeleted) => {
        this.refreshPhotos$.next();
        this.deleteDialog.closeAll();
      },
      error: (err) => {
        console.error('Delete failed', err);
      },
    });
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
      width: '300px',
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

  //comment part
  reloadComments(){
    this.refreshComments$.next();
  }
}
