import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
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
  private readonly route = inject(ActivatedRoute);

  protected readonly loggedInUser = this.authService.user;

  protected readonly viewedUsername = signal<string>('');
  protected readonly isOwnProfile = signal(true);

  protected isEditingName = false;
  protected editedName = '';

  protected readonly recipes = signal<RecipeListItem[]>([]);
  protected readonly totalRecipes = signal(0);
  protected readonly loading = signal(false);

  protected readonly pageIndex = signal(0);
  protected readonly pageSize = signal(3);
  protected readonly pageSizeOptions = [3, 6, 9];

  ngOnInit(): void {
    this.route.paramMap.subscribe(params => {
      const usernameParam = params.get('username');
      const currentUser = this.loggedInUser();

      this.pageIndex.set(0);

      if (!usernameParam || usernameParam === currentUser?.username) {
        this.isOwnProfile.set(true);
        this.viewedUsername.set(currentUser?.username ?? '');
      } else {
        this.isOwnProfile.set(false);
        this.viewedUsername.set(usernameParam);
      }

      this.loadRecipes();
    });
  }

  startEditName(): void {
    if (!this.isOwnProfile()) return;
    this.editedName = this.loggedInUser()?.username ?? '';
    this.isEditingName = true;
  }

  onNameInput(event: Event): void {
    this.editedName = (event.target as HTMLInputElement).value;
  }

  saveName(): void {
    const newName = this.editedName.trim();
    const current = this.loggedInUser();
    if (newName === '' || !current) {
      return;
    }

    this.userService.updateUser(current.id, newName).subscribe({
      next: () => {
        this.authService.refreshToken().subscribe({
          next: () => {
            this.isEditingName = false;
            this.viewedUsername.set(this.loggedInUser()?.username ?? '');
          },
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

  private loadRecipes(): void {
    const username = this.viewedUsername();
    if (!username) return;

    this.loading.set(true);
    const skip = this.pageIndex() * this.pageSize();

    this.recipeService.getRecipesFiltered({
      searchBy: 'author',
      search: username,
      skip: skip,
      top: this.pageSize()
    }).subscribe({
      next: (result) => {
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
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.loadRecipes();
  }
}