import { Component } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { MatCardModule } from '@angular/material/card';
import { Router } from '@angular/router';
import { Carousel } from '../carousel/carousel';

@Component({
  selector: 'app-dashboard',
  imports: [MatCardModule,Carousel],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class Dashboard {

  constructor(
    protected readonly authService:AuthService, 
    protected readonly router:Router
  ) {
  }

  goToRecipes(){
    this.router.navigate(["/recipes"]);
  }

  goToAdd(){
    this.router.navigate(["/recipe-form"])
  }

}
