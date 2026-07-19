import { CommonModule } from '@angular/common';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { map, switchMap } from 'rxjs';
import { RecipeService } from '../../services/recipe.service';
import { AuthService } from '../../services/auth.service';
import { Recipe } from '../../models/recipe.interface';
import { MatDialog } from '@angular/material/dialog';
import { Popup } from '../popup/popup';

@Component({
  selector: 'app-car-details',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatIconModule],
  templateUrl: './recipe-details.component.html',
  styleUrl: './recipe-details.component.scss'
})
export class RecipeDetailsComponent {
  // car$ is an Observable that emits the selected car from the API.
  protected readonly recipe$;

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly recipeService: RecipeService,
    private readonly authService:AuthService,
    private readonly dialog: MatDialog
  ) {
    // Read the id from the /cars/:id route, then request that car from CarsService.
    this.recipe$ = this.route.params.pipe(
      // Convert the route parameter from string to number.
      map(params => `${params['id']}`),
      // Use the id to call the API. If the route id changes, this runs again.
      switchMap(id => this.recipeService.getRecipeById(id))
    )
  }

  isAdmin() : boolean {
    return this.authService.user()?.role == "Admin";
  }

  currentUserId() : string | undefined{
    return this.authService.user()?.id;
  }

  addPhoto(){
    
  }

  goToEditRecipe(id:String) : void{
    this.router.navigate(['edit-recipe',id])
  }

  backToRecipes() : void{
    this.router.navigate(['recipes'])
  }

  openIngredientsPopup(recipe: any): void {
    this.dialog.open(Popup, {
      data: { recipe },
      width: '500px',
      maxHeight: '80vh'
    });
  }
  
}