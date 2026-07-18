import { Component, OnDestroy, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { MatIconModule } from '@angular/material/icon';
import { RecipeService } from '../../services/recipe.service';
import { Observable, Subscription } from 'rxjs';
import { DashboardChart } from "../dashboard-chart/dashboard-chart";



@Component({
  selector: 'app-dashboard-admin',
  imports: [MatIconModule, DashboardChart],
  templateUrl: './dashboard-admin.html',
  styleUrl: './dashboard-admin.scss',
})

export class DashboardAdmin {

  //recipe stuff
  protected recipeDatesObservable?:Observable<{CreatedAt:string}[]>;
  protected recipeDatesSubscription?:Subscription;
  protected noRecipes?:number; 

  confirmedDays:number = 10;
  chartDays:number = 0

  chart: any = [];

  constructor(
    protected readonly authService:AuthService,
    protected readonly recipeService:RecipeService
  ) {
  }

  updateDays(event:Event){
    const inputElement = event.target as HTMLInputElement;
    const converted = parseInt(inputElement.value) || 10;
    this.chartDays = converted;
  }

  updateChart(){
    this.confirmedDays = this.chartDays;
    console.log('Sending to child:', this.confirmedDays);
  }
 
}
