import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { Router } from '@angular/router';
import { Recipe } from '../../models/recipe.interface';
import { RecipeService } from '../../services/recipe.service';
import { Category } from '../../shared/enums/category.enum';
import { Difficulty } from '../../shared/enums/difficulty.enum';
import { IngredientSearch } from "../ingredient-search/ingredient-search";

@Component({
  selector: 'app-car-form',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    IngredientSearch
],
  templateUrl: './recipe-form.component.html',
  styleUrl: './recipe-form.component.scss'
})
export class RecipeFormComponent implements OnInit {
  // recipeName dropdown options come from the CarrecipeName enum, excluding the "All" filter option.
  protected readonly category = Object.values(Category).filter(key => isNaN(Number(key)));
  protected readonly diffSel = Object.values(Difficulty).filter(key => isNaN(Number(key)));


  // Reactive form that represents the fields needed to create a new car.
  protected readonly recipeForm = new FormGroup({
    // Id is disabled in the UI, but getRawValue() still includes it on submit.
    recipeName: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    category: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    difficulty: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    instructions: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    servings: new FormControl(0, { nonNullable: true, validators: [Validators.required, Validators.min(1)] }),
    cookTime: new FormControl(0, { nonNullable: true, validators: [Validators.required,Validators.min(10)] }),
    prepTime: new FormControl(0, { nonNullable: true, validators: [Validators.required,Validators.min(10)] })

  });

  constructor(
    private readonly recipeService: RecipeService,
    private readonly router: Router
  ) {}

  ngOnInit(): void {
    // Load all cars so we can calculate the next id before the user submits the form.
    
  }

  // These getters make the template validation checks easier to read.
  get recipeName(): FormControl {
    return this.recipeForm.get('recipeName') as FormControl;
  }

  get difficulty(): FormControl {
    return this.recipeForm.get('difficulty') as FormControl;
  }

  get servings(): FormControl {
    return this.recipeForm.get('servings') as FormControl;
  }

  get cookTime(): FormControl {
    return this.recipeForm.get('cookTime') as FormControl;
  }

  get prepTime():FormControl{
    return this.recipeForm.get('prepTime') as FormControl;
  }

  handleSelection(eventData: { id: string; quantity: string }) {
    //to do replace with adding ingredients to recipe
    console.log('Received ID:', eventData.id);
    console.log('Received Quantity:', eventData.quantity);
  }

  protected onSubmit(): void {
    // Stop if any validator fails.
    if (this.recipeForm.invalid) {
      return;
    }

    // getRawValue() includes disabled controls, so the disabled id is included here.
    const recipe = this.recipeForm.getRawValue() as unknown as Recipe;

    // POST the new car, then navigate to the details page for the created car.
    this.recipeService.createRecipe(recipe).subscribe(createdCar => {
      this.router.navigate(['/cars', createdCar.id]);
    });
  }
}