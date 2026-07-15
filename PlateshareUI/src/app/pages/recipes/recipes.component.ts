import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { RecipeService } from '../../services/recipe.service';
import { Category } from '../../shared/enums/category.enum';
import { RecipeCard } from '../../shared/recipe-card/recipe-card';
import { environment } from '../../../environments/environment.development';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';


@Component({
  selector: 'app-recipes',
   imports: [
    CommonModule,
    RouterLink,
    RouterOutlet,
    RecipeCard,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule
  ],
  templateUrl: './recipes.component.html',
  styleUrl: './recipes.component.scss'
})
export class RecipesComponent {
  // Options for the category dropdown in the template.
  protected readonly categories = Object.values(Category).filter(k => isNaN(Number(k)));

  // recipes$ is an Observable. The template subscribes to it with the async pipe.
  protected readonly recipes$;

  // Currently selected category filter.
  protected selectedBrand = Category.Appetizer;

  constructor(private readonly recipeService: RecipeService) {
    this.recipes$ = this.recipeService.getAllRecipes();
  }

    photoUrl(recipe: any): string | null {
    const path = recipe?.photos?.[0]?.imgPath;
    return path ? `${environment.apiUrl}/${path}` : null;
  }
}