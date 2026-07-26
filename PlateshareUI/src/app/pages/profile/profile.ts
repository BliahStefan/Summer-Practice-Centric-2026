import { CommonModule } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { RecipeCard } from '../../shared/recipe-card/recipe-card';
import { RecipeService } from '../../services/recipe.service';
import { AuthService } from '../../services/auth.service';
import { UserService } from '../../services/user.service';
import { RecipeListItem } from '../../models/recipe.list.item.interface';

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

  protected readonly loggedUser = this.authService.user;

  // username din URL (dacă e profil public) sau null (profilul meu)
  protected readonly profileUsername = signal<string | null>(null);

  // numele afișat: din URL dacă e profil străin, altfel al meu
  protected displayName(): string {
    return this.profileUsername() ?? this.loggedUser()?.username ?? '';
  }

  // e profilul meu? (dacă nu există username în URL, sau coincide cu al meu)
  protected isOwnProfile(): boolean {
    const urlName = this.profileUsername();
    return !urlName || urlName === this.loggedUser()?.username;
  }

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
      const username = params.get('username');
      this.profileUsername.set(username);
      this.pageIndex.set(0);
      this.loadRecipes();
    });
  }

  startEditName(): void {
    this.editedName = this.displayName();
    this.isEditingName = true;
  }

  onNameInput(event: Event): void {
    this.editedName = (event.target as HTMLInputElement).value;
  }

  saveName(): void {
    const newName = this.editedName.trim();
    const current = this.loggedUser();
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

  private loadRecipes(): void {
    this.loading.set(true);

    this.recipeService.getRecipesFiltered({
      username: this.displayName(),
      skip: this.pageIndex() * this.pageSize(),
      top: this.pageSize()
    }).subscribe({
      next: (result) => {
        this.recipes.set(result.items);
        this.totalRecipes.set(result.total);
        this.loading.set(false);
      },
      error: () => {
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