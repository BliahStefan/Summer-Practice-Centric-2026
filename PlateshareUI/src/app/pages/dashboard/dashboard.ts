import { Component } from '@angular/core';
import { DashboardUser } from '../dashboard-user/dashboard-user';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-dashboard',
  imports: [DashboardUser],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class Dashboard {

  constructor(protected readonly authService:AuthService) {
    
  }

}
