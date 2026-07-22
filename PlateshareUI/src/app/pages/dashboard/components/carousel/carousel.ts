import { Component, CUSTOM_ELEMENTS_SCHEMA, ViewChild, ElementRef, AfterViewInit, OnDestroy } from '@angular/core';
import { RecipeService } from '../../../../services/recipe.service';
import { AsyncPipe, CommonModule } from '@angular/common';
import { Subscription } from 'rxjs';
import { Router } from '@angular/router';
import { environment } from '../../../../../environments/environment.development';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-carousel',
  imports: [AsyncPipe,MatCardModule,CommonModule],
  templateUrl: './carousel.html',
  styleUrl: './carousel.scss',
  schemas: [CUSTOM_ELEMENTS_SCHEMA],
})
export class Carousel implements AfterViewInit, OnDestroy {
  protected readonly recipesItems$;
  private recipesSubscription?: Subscription;
  protected readonly apiUrl = environment.apiUrl;
  protected noRecipes?:Number = 3;
  protected recipes?:PhotoCardInterface[]

  @ViewChild('swiperRef') swiperRef!: ElementRef;

  constructor(
    private readonly recipeService: RecipeService,
    private readonly router:Router
  ) {
    this.recipesItems$ = this.recipeService.getAllPhotoCards();
  }

  ngAfterViewInit() {
    this.recipesSubscription = this.recipesItems$.subscribe((received) => {
      let recipes = received.items;
      if (recipes && recipes.length > 0) {
        setTimeout(() => {
          this.initSwiper();
        }, 50);
      }else{
        console.error("Could not init carousel")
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