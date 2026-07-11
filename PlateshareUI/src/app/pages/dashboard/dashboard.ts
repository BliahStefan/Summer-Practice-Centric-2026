import { Component } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { RecipeService } from '../../services/recipe.service';
import { MatCardModule } from '@angular/material/card';
import { Router } from '@angular/router';


@Component({
  selector: 'app-dashboard',
  imports: [MatCardModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class Dashboard {

  constructor(
    protected readonly authService:AuthService, 
    protected readonly recipeService:RecipeService,
    protected readonly router:Router
  ) {
    
  }

  goToRecipes(){
    this.router.navigate(["/recipes"]);
  }

  goToAdd(){
    this.router.navigate(["/recipe-form"])
  }

}
