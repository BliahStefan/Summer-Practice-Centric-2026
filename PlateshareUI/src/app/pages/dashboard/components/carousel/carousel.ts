import { Component, CUSTOM_ELEMENTS_SCHEMA, ViewChild, ElementRef, AfterViewInit, OnDestroy } from '@angular/core';
import { RecipeService } from '../../../../services/recipe.service';
import { AsyncPipe } from '@angular/common';
import { Subscription } from 'rxjs';
import { Router } from '@angular/router';
import { environment } from '../../../../../environments/environment.development';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-carousel',
  imports: [AsyncPipe,MatCardModule],
  templateUrl: './carousel.html',
  styleUrl: './carousel.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class Carousel implements AfterViewInit, OnDestroy {
  protected readonly recipes$;
  private recipesSubscription?: Subscription;
  protected readonly apiUrl = environment.apiUrl;
  protected noRecipes?:Number = 3;

  @ViewChild('swiperRef') swiperRef!: ElementRef;

  constructor(
    private readonly recipeService: RecipeService,
    private readonly router:Router
  ) {
    this.recipes$ = this.recipeService.getAllPhotoCards();
  }

  ngAfterViewInit() {
    this.recipesSubscription = this.recipes$.subscribe((recipes) => {
      if (recipes && recipes.length > 0) {
        this.noRecipes = recipes.length;
        setTimeout(() => {
          this.initSwiper();
        }, 50);
      }
    });
  }

  private initSwiper() {
    const swiperEl = this.swiperRef?.nativeElement;
    if (!swiperEl) return;

    const swiperParams = {
      slidesPerView: 5,
      slidesPerGroup: 1,
      freeMode: true,
      speed: 10000,
      loop: true,
      autoplay: {
        delay: 0,
        disableOnInteraction: true,
      },
    };

    Object.assign(swiperEl, swiperParams);
    swiperEl.initialize();
  }

  ngOnDestroy() {
    if (this.recipesSubscription) {
      this.recipesSubscription.unsubscribe();
    }
  }

  goToRecipe(id:string){
    this.router.navigate(['/recipes',id])
  }
}