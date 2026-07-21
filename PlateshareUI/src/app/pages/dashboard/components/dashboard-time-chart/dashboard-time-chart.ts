import { Component, effect, input } from '@angular/core';
import { RecipeService } from '../../../../services/recipe.service';
import { Observable, Subscription } from 'rxjs';
import { Chart } from 'chart.js/auto';

interface ChartData {
  dates: string[];
  recipesPosted: number[];
}

@Component({
  selector: 'app-dashboard-time-chart',
  imports: [],
  templateUrl: './dashboard-time-chart.html',
  styleUrl: './dashboard-time-chart.scss',
})
export class DashboardTimeChart {
  //recipe stuff
  protected recipeDatesObservable: Observable<{ CreatedAt: string }[]>;
  protected recipeDatesSubscription?: Subscription;
  protected noRecipes?: number;

  days = input<number>(10);

  chart: any = [];

  constructor(protected readonly recipeService: RecipeService) {
    this.recipeDatesObservable = this.recipeService.getRecipeDates(this.days());

    effect(() => {
      this.recipeDatesSubscription?.unsubscribe();
      this.recipeDatesObservable = this.recipeService.getRecipeDates(this.days());
      this.initChartData();
    });
  }

  ngOnInit(): void {}

  initChartData() {
    this.recipeDatesSubscription = this.recipeDatesObservable.subscribe((receivedDates) => {
      if (receivedDates && receivedDates.length) {
        this.noRecipes = receivedDates.length;
        console.log(receivedDates);
        const mappedDates: string[] = receivedDates.map((el) => el.CreatedAt.split('T')[0]);

        let chartData = this.interpolateDates(mappedDates);
        this.drawChart(chartData);
      }
    });
  }

  drawChart(chartData: ChartData) {
    if (this.chart && typeof this.chart.destroy === 'function') {
      this.chart.destroy();
    }

    this.chart = new Chart('timeCanvas', {
      type: 'bar',
      data: {
        labels: chartData.dates,
        datasets: [
          {
            label: `Recipes posted over ${this.days()} days`,
            data: chartData.recipesPosted,
            borderWidth: 1,
          },
        ],
      },
      options: {
        scales: {
          y: {
            ticks:{
              stepSize:1
            }
          },
        },
      },
    });
  }

  interpolateDates(recipeDates: string[]): ChartData {
    let chartData: ChartData = {
      dates: [],
      recipesPosted: [],
    };

    chartData.dates = this.getDatesInRange();

    chartData.dates.forEach((currDate) => {
      let recipesPosted = recipeDates.filter((date) => date === currDate).length;
      chartData.recipesPosted.push(recipesPosted);
    });

    return chartData;
  }

  getDatesInRange() {
    let dateList = [];

    let now = new Date();

    for (let i = this.days(); i >= 0; i--) {
      let pasteDate = new Date(now);
      pasteDate.setDate(pasteDate.getDate() - i);

      let rawIsoString = pasteDate.toISOString();
      let dateOnlyIso = rawIsoString.split('T')[0];

      dateList.push(dateOnlyIso);
    }

    return dateList;
  }

  ngOnDestroy(): void {
    this.recipeDatesSubscription?.unsubscribe();
    if(this.chart && typeof this.chart.destroy === 'function'){
      this.chart.destroy();
    }
  }
}
