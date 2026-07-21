import { Component, OnDestroy, OnInit } from '@angular/core';
import { RecipeService } from '../../../../services/recipe.service';
import { Observable, Subscription } from 'rxjs';
import { Chart } from 'chart.js/auto';


@Component({
  selector: 'app-dashboard-category-chart',
  imports: [],
  templateUrl: './dashboard-category-chart.html',
  styleUrl: './dashboard-category-chart.scss',
})
export class DashboardCategoryChart implements OnInit,OnDestroy{

  private categoriesObservable?
  private categoriesSubscription?: Subscription | undefined

  chart: any = [];

  constructor(
    private readonly recipeService:RecipeService
  ){
    this.categoriesObservable = this.recipeService.getRecipeCategories();
  }

  ngOnInit(): void {
      

      this.categoriesSubscription = this.categoriesObservable?.subscribe(
        (received) => {
          let categories = received.items;
          if(categories && categories.length > 0){
            let categoryOccurences = this.countCategoryOccurence(categories);
            this.drawChart(categoryOccurences);
          }
        }
      );
  }

  drawChart(occurences:Record<string,number>){
    const labels = Object.keys(occurences);
    const values = Object.values(occurences);

    const data = {
      labels: labels,
      datasets: [{
        label: 'Recipes by Category',
        data: values,
        backgroundColor: [
          'rgb(255, 99, 132)',
          'rgb(54, 162, 235)',
          'rgb(255, 205, 86)'
        ],
        hoverOffset: 4
      }]
    };

    this.chart = new Chart('categoryCanvas', {
          type: 'doughnut',
          data: data});
  }


  countCategoryOccurence(categories:{Category:string}[]){
    let categoryCounts = categories.reduce((acc,el) =>{
      const name = el.Category;
      acc[name] = (acc[name] || 0) + 1;
      return acc
    },{} as Record<string,number>)

    return categoryCounts;

  }

  ngOnDestroy(): void {
      this.categoriesSubscription?.unsubscribe();
  }

}
