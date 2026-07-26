import { Component, OnDestroy, OnInit } from '@angular/core';
import { AuthService } from '../../../../services/auth.service';
import { MatCardModule } from '@angular/material/card';
import { Router } from '@angular/router';
import { RecipeService } from '../../../../services/recipe.service';
import { Observable, Subscription } from 'rxjs';
import { Carousel } from '../carousel/carousel';

@Component({
  selector: 'app-dashboard-user',
  imports: [MatCardModule,Carousel],
  templateUrl: './dashboard-user.html',
  styleUrl: './dashboard-user.scss',
})
export class DashboardUser implements OnInit,OnDestroy{

  protected randomId:string|null = null;
  private idObservable:Observable<{items:{Id:string}[]}>
  private idSubscription?:Subscription 

  ngOnInit(): void {
   this.idSubscription = this.idObservable.subscribe(
      (received) => {
        let recipeIds = received.items;
        if(recipeIds && recipeIds.length > 0) {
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

  goToMyProfile(){
    this.router.navigate(["profile"]);
  }

  goToRandomRecipe(){
    if(this.randomId !== null)
      this.router.navigate(["/recipes",this.randomId]);
  }


  ngOnDestroy(): void {
      this.idSubscription?.unsubscribe();
  }
}
