import { Component, OnDestroy, OnInit, output, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IngredientService } from '../../services/ingredient.service';
import { Ingredient } from '../../models/ingredient.interface';
import { Subscription } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { Measurement } from '../../shared/enums/measurment.interface';

@Component({
  selector: 'app-ingredient-search',
  standalone: true, 
  imports: [CommonModule, FormsModule], 
  templateUrl: './ingredient-search.html',
  styleUrl: './ingredient-search.scss',
})
export class IngredientSearch implements OnInit, OnDestroy {
  
  private ingredients: Ingredient[] = [];
  private ingredientSubscription!: Subscription;
  searchResults: Ingredient[] = [];

  protected readonly unitOptions = Object.keys(Measurement).filter(key => isNaN(Number(key)));

  onIngredientSelected = output<{id: string, name: string, quantity: number, unit: number}>();
  quantity = signal<number>(0);
  unit = signal<number>(0); 
  searched = false;

  constructor(
    private readonly ingredientService: IngredientService,
  ){}
  
  ngOnInit(): void {
    this.ingredientSubscription = this.ingredientService.getAllIngredients().subscribe({
      next: (ingredients) => {
        this.ingredients = ingredients;
      }
    });
  }
  
  getResults(searchvalue: any) {
    const value = searchvalue.target.value;

    if (value === "") {
      this.searchResults = [];
      this.searched = false;
      return;
    }

    this.searched = true;
    this.searchResults = this.ingredients.filter((ingredient) => {
      if (ingredient) {
        return ingredient.name.toLowerCase().startsWith(value.toLowerCase());
      }
      return false;
    });
  }

  selectIngredient(ingredient: Ingredient) {
    this.onIngredientSelected.emit({
      id: ingredient.id,
      name: ingredient.name,
      quantity: Number(this.quantity()),
      unit: Number(this.unit())          
    });
  }

  ngOnDestroy(): void {
    if (this.ingredientSubscription) {
      this.ingredientSubscription.unsubscribe();
    }
  }
}