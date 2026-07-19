import { Component, OnDestroy, OnInit } from '@angular/core';
import { AuthService } from '../../../../services/auth.service';
import { MatIconModule } from '@angular/material/icon';
import { RecipeService } from '../../../../services/recipe.service';
import { MatCardModule } from '@angular/material/card';
import { PhotoService } from '../../../../services/photo.service';
import { UserService } from '../../../../services/user.service';
import { AsyncPipe } from '@angular/common';
import { DashboardCategoryChart } from '../dashboard-category-chart/dashboard-category-chart';
import { DashboardTimeChart } from '../dashboard-time-chart/dashboard-time-chart';

@Component({
  selector: 'app-dashboard-admin',
  imports: [MatIconModule, MatCardModule, AsyncPipe,DashboardTimeChart,DashboardCategoryChart],
  templateUrl: './dashboard-admin.html',
  styleUrl: './dashboard-admin.scss',
})

export class DashboardAdmin{

  //observables
  protected recipes$;
  protected users$
  protected photos$;

  confirmedDays:number = 10;
  chartDays:number = 0


  constructor(
    protected readonly authService:AuthService,
    protected readonly recipeService:RecipeService,
    protected readonly photoService:PhotoService,
    protected readonly userService:UserService
  ) {
    this.recipes$ = this.recipeService.getRecipeIds();
    this.users$ = this.userService.getUserIds();
    this.photos$ = this.photoService.getPhotoIds();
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
