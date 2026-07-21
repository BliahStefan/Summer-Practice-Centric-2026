import { CommonModule } from '@angular/common';
import { Component, signal, inject, OnInit, input, Input } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { RecipeService } from '../../services/recipe.service';
import { Category } from '../../shared/enums/category.enum';
import { RecipeCard } from '../../shared/recipe-card/recipe-card';
import { RecipeListItem } from '../../models/recipe.list.item.interface';
//import { recipeQuery } from '../../models/recipeRequest.interface';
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
    MatIconModule,
    MatPaginatorModule,
  ],
  templateUrl: './recipes.component.html',
  styleUrl: './recipes.component.scss',
})
export class RecipesComponent implements OnInit {
  private readonly recipeService = inject(RecipeService);

  protected readonly categories = Object.values(Category).filter((k) => isNaN(Number(k)));

  protected readonly recipes = signal<RecipeListItem[]>([]);
  protected readonly totalRecipes = signal(0);
  protected readonly loading = signal(false);

  protected readonly pageIndex = signal(0);
  protected readonly pageSize = signal(6);
  protected readonly pageSizeOptions = [3, 6, 9, 12];

  protected readonly categoriesFilter = signal('');
  protected readonly levelFilter = signal('');
  protected readonly searchBy = signal('recipeName');
  protected readonly searchString = signal('');
  protected readonly totalTimeFilter = signal('');
  protected readonly sortBy = signal('newest');

  private searchpooling?: any;

  ngOnInit(): void {
    this.loadPage();
  }

  private loadPage(): void {
    this.loading.set(true);
    this.recipeService
      .getRecipesFiltered({
        search: this.searchString(),
        searchBy: this.searchBy(),
        category: this.categoriesFilter(),
        difficulty: this.levelFilter(),
        totalTime: this.totalTimeFilter(),
        sortBy: this.sortBy(),
        skip: this.pageIndex() * this.pageSize(),
        top: this.pageSize(),
      })
      .subscribe({
        next: (result) => {
          this.recipes.set(result.items);
          this.totalRecipes.set(result.total);
          this.loading.set(false);
        },
        error: () => {
          this.loading.set(false);
        },
      });
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.loadPage();
  }

  onSearchChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.searchBy.set(value);
    this.pageIndex.set(0);
    this.loadPage();
  }

  onSearchStringChange(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.searchString.set(value);

    clearTimeout(this.searchpooling);
    this.searchpooling = setTimeout(() => {
      this.pageIndex.set(0);
      this.loadPage();
    }, 300);
  }

  onCategoryChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.categoriesFilter.set(value);
    this.pageIndex.set(0);
    this.loadPage();
  }
  onDifficultyChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.levelFilter.set(value);
    this.pageIndex.set(0);
    this.loadPage();
  }
  onTotalTimeChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.totalTimeFilter.set(value);
    this.pageIndex.set(0);
    this.loadPage();
  }
  onSortChange(event: Event): void {
    const value = (event.target as HTMLSelectElement).value;
    this.sortBy.set(value);
    this.pageIndex.set(0);
    this.loadPage();
  }
}
