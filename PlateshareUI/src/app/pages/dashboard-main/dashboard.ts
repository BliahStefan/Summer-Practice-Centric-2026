import { Component } from '@angular/core';
import { DashboardUser } from './components/dashboard-user/dashboard-user';
import { DashboardAdmin } from './components/dashboard-admin/dashboard-admin';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-dashboard',
  imports: [DashboardUser, DashboardAdmin],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class Dashboard {

  constructor(protected readonly authService:AuthService) {
    
  }

}
