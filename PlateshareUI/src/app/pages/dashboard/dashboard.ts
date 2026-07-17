import { Component, OnDestroy, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { MatCardModule } from '@angular/material/card';
import { Router } from '@angular/router';
import { Carousel } from '../carousel/carousel';
import { RecipeService } from '../../services/recipe.service';
import { Observable, Subscription } from 'rxjs';

@Component({
  selector: 'app-dashboard',
  imports: [MatCardModule,Carousel],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class Dashboard implements OnInit,OnDestroy{

  private randomId:string|null = null;
  private idObservable:Observable<{Id:string}[]>
  private idSubscription:Subscription | undefined

  ngOnInit(): void {
   this.idSubscription = this.idObservable.subscribe(
      (recipeIds : {Id:string}[]) => {
        if(recipeIds && recipeIds.length > 0) {
          console.log(recipeIds);
          let randomIndex = Math.floor(Math.random()*recipeIds.length);
          
          this.randomId = recipeIds[randomIndex].Id;
        }
      });
  }

  constructor(
    protected readonly authService:AuthService, 
    protected readonly router:Router,
    protected readonly recipeService:RecipeService
  ) {
    this.idObservable = this.recipeService.getRecipeIds();
  }

  goToRecipes(){
    this.router.navigate(["/recipes"]);
  }

  goToAdd(){
    this.router.navigate(["/recipe-form"])
  }

  goToRandomRecipe(){
    if(this.randomId !== null)
      this.router.navigate(["/recipes",this.randomId]);
  }

  ngOnDestroy(): void {
      if(this.idSubscription)
        this.idSubscription.unsubscribe();
  }
}
