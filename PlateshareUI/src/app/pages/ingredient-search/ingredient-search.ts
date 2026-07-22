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

  onIngredientSelected = output<{ id: string, name: string, quantity: number, unit: number }>();
  quantity = signal<number>(0);
  unit = signal<number>(-1);
  searched = false;

  protected selectionError = signal<string | null>(null);

  constructor(
    private readonly ingredientService: IngredientService,
  ) {}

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
        let ingredientComps = ingredient.name.split(" ")
        for(let word of ingredientComps){
          if(word.toLowerCase().startsWith(value.toLowerCase())){
            return true;
          }
        }
        return false
      }
      return false;
    });
  }

  selectIngredient(ingredient: Ingredient) {
    const qty = Number(this.quantity());
    const unitValue = Number(this.unit());

    if (!qty || isNaN(qty) || qty <= 0) {
      this.selectionError.set('Enter a valid amount (greater than 0).');
      return;
    }

    if (unitValue < 0 || isNaN(unitValue)) {
      this.selectionError.set('Select a measurement unit.');
      return;
    }

    this.selectionError.set(null);

    this.onIngredientSelected.emit({
      id: ingredient.id,
      name: ingredient.name,
      quantity: qty,
      unit: unitValue
    });

    this.quantity.set(0);
    this.unit.set(-1);
    this.searchResults = [];
    this.searched = false;
  }

  ngOnDestroy(): void {
    if (this.ingredientSubscription) {
      this.ingredientSubscription.unsubscribe();
    }
  }
}