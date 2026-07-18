import { Component } from '@angular/core';
import { DashboardAdmin } from '../dashboard-admin/dashboard-admin';
import { DashboardUser } from '../dashboard-user/dashboard-user';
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
