import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { RecipeService } from '../../services/recipe.service';
import { startWith, switchMap } from 'rxjs';
import { Category } from '../../shared/enums/category.enum';

@Component({
  selector: 'app-cars',
  imports: [CommonModule,  MatCardModule, MatIconModule, MatListModule,RouterLink,RouterOutlet],
  templateUrl: './recipes.component.html',
  styleUrl: './recipes.component.scss'
})
export class RecipesComponent {
  // Create the list of options used by the brand dropdown in the template.
  protected readonly categories = Object.values(Category);

  // cars$ is an Observable. The template subscribes to it with the async pipe.
  protected readonly recipes$;

  // Keep the currently selected brand. The default is All, so every car is visible.
  protected selectedBrand = Category.Appetizer;

  constructor(private readonly recipeService: RecipeService) {
    // Load the cars when the component opens, then reload them whenever recipeService says the list changed.
    // This is useful after deleting or creating a car, because the parent CarsComponent is not recreated.
    this.recipes$ = this.recipeService.getAllRecipes();
  }

  
}