import { Component, CUSTOM_ELEMENTS_SCHEMA, ViewChild, ElementRef, AfterViewInit, OnDestroy } from '@angular/core';
import { RecipeService } from '../../services/recipe.service';
import { AsyncPipe } from '@angular/common';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-carousel',
  imports: [AsyncPipe],
  templateUrl: './carousel.html',
  styleUrl: './carousel.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class Carousel implements AfterViewInit, OnDestroy {
  protected readonly recipes$;
  private dataSubscription?: Subscription;

  @ViewChild('swiperRef') swiperRef!: ElementRef;

  constructor(private readonly recipeService: RecipeService) {
    this.recipes$ = this.recipeService.getAllRecipes();
  }

  ngAfterViewInit() {
    this.dataSubscription = this.recipes$.subscribe((recipes) => {
      if (recipes && recipes.length > 0) {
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
    if (this.dataSubscription) {
      this.dataSubscription.unsubscribe();
    }
  }
}