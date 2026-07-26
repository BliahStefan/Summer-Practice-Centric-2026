import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { environment } from '../../../environments/environment.development';
import { AuthService } from '../../services/auth.service';
import { RouterLink } from '@angular/router';

export interface RecipeCardData {
  recipeName?: string;
  instructions?: string;
  category?: string;
  createdAt?:string;
  difficulty?: string;
  prepTime?: number;
  cookTime?: number;
  servings?: number;
  imageUrl?: string | null;
  user?:{id:string,username:string};
}

@Component({
  selector: 'app-recipe-card',
  imports: [CommonModule, MatCardModule, RouterLink],
  templateUrl: './recipe-card.html',
  styleUrl: './recipe-card.scss',
})
export class RecipeCard {
  @Input() recipe: RecipeCardData | null = null; 

  protected apiUrl = environment.apiUrl;
  protected currentDate = new Date().toISOString();

  constructor(protected authService:AuthService) {
    
  }

  get totalTime(): number {
    return (+(this.recipe?.prepTime ?? 0)) + (+(this.recipe?.cookTime ?? 0));
  }

  get imageSrc(): string | null {
    const url = this.recipe?.imageUrl;
    if (!url) {
      return null;
    }
    if (url.startsWith('blob:') || url.startsWith('data:') || url.startsWith('http')) {
      return url;
    }
    return `${this.apiUrl}/${url}`;
  }
}