import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { RecipeCard } from '../../shared/recipe-card/recipe-card';
import { RecipeService } from '../../services/recipe.service';
import { AuthService } from '../../services/auth.service';
import { RecipeListItem } from '../../models/recipe.list.item.interface';
import { UserService } from '../../services/user.service';
@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, RouterLink, RecipeCard, MatPaginatorModule],
  templateUrl: './profile.html',
  styleUrl: './profile.scss'
})
export class Profile implements OnInit {
  private readonly recipeService = inject(RecipeService);
  private readonly authService = inject(AuthService);
  private readonly userService = inject(UserService);

  protected readonly user = this.authService.user;

  protected isEditingName = false;
  protected editedName = '';

  protected readonly recipes = signal<RecipeListItem[]>([]);
  protected readonly totalRecipes = signal(0);
  protected readonly loading = signal(false);

  protected readonly pageIndex = signal(0);
  protected readonly pageSize = signal(3);
  protected readonly pageSizeOptions = [3, 6, 9];

  ngOnInit(): void {
    this.loadMyRecipes();
  }


  startEditName(): void {
    this.editedName = this.user()?.username ?? '';
    this.isEditingName = true;
  }

  onNameInput(event: Event): void {
    this.editedName = (event.target as HTMLInputElement).value;
  }

  saveName(): void {
    const newName = this.editedName.trim();
    const current = this.user();
    if (newName === '' || !current) {
      return;
    }

    this.userService.updateUser(current.id, newName).subscribe({
      next: () => {
        this.authService.refreshToken().subscribe({
          next: () => this.isEditingName = false,
          error: () => this.isEditingName = false
        });
      },
      error: () => {
        this.isEditingName = false;
      }
    });
  }

  cancelEditName(): void {
    this.isEditingName = false;
    this.editedName = '';
  }


 private loadMyRecipes(): void {
  this.loading.set(true);
  const skip = this.pageIndex() * this.pageSize();
  console.log('LOADING skip:', skip, 'top:', this.pageSize());

  this.recipeService.getRecipesFiltered({
    searchBy: 'author',
    search: this.user()?.username ?? '',
    skip: skip,
    top: this.pageSize()
  }).subscribe({
    next: (result) => {
      console.log('RESULT items:', result.items.length, 'total:', result.total);
      this.recipes.set(result.items);
      this.totalRecipes.set(result.total);
      this.loading.set(false);
    },
    error: (err) => {
      console.error('LOAD FAILED:', err);
      this.loading.set(false);
    }
  });
}

  onPageChange(event: PageEvent): void {
  console.log('PAGE:', event.pageIndex, event.pageSize);
  this.pageIndex.set(event.pageIndex);
  this.pageSize.set(event.pageSize);
  this.loadMyRecipes();
}
}