import { Component } from '@angular/core';
import { IngredientSearch } from "../ingredient-search/ingredient-search";

@Component({
  selector: 'app-edit-recipe',
  imports: [IngredientSearch],
  templateUrl: './edit-recipe.html',
  styleUrl: './edit-recipe.scss',
})
export class EditRecipe {

  handleSelection(eventData: { id: string; quantity: string }) {
    //to do replace with adding ingredients to recipe
    console.log('Received ID:', eventData.id);
    console.log('Received Quantity:', eventData.quantity);
  }

}
