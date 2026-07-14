import { Component, OnDestroy, OnInit, output, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IngredientService } from '../../services/ingredient.service';
import { Ingredient } from '../../models/ingredient.interface';
import { Subscription } from 'rxjs';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-ingredient-search',
  imports: [CommonModule,FormsModule],
  templateUrl: './ingredient-search.html',
  styleUrl: './ingredient-search.scss',
})



export class IngredientSearch implements OnInit,OnDestroy{
  
  private ingredients:Ingredient[] = [];
  private ingredientSubscription!:Subscription
  searchResults:Ingredient[] = [];

  onIngredientSelected = output<{id:string, name:string, quantity:string}>();
  quantity = signal<string>('');
  searched = false;


  constructor(
    private readonly ingredientService: IngredientService,
  ){}
  
  ngOnInit(): void {
      this.ingredientSubscription = this.ingredientService.getAllIngredients().subscribe({
        next:(ingredients)=>{
          this.ingredients = ingredients;
        }
      })
  }

  
  getResults(searchvalue:any){
      var value = searchvalue.target.value;

      if(value === ""){
        this.searchResults = [];
        this.searched = false;
        return;
      }

      this.searched = true;
      this.searchResults = this.ingredients.filter((ingredient) => {
        if (ingredient) {
          return ingredient.name.toLowerCase().startsWith(value.toLowerCase())
        }
        return false;
      });
  }

  selectIngredient(ingredient:Ingredient){

    this.onIngredientSelected.emit({
      id:ingredient.id,
      name: ingredient.name,
      quantity:this.quantity()
    });
  }

  ngOnDestroy(): void {
      this.ingredientSubscription.unsubscribe();
  }
}
