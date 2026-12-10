import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { DashboardService } from '../../services/dashboard-service';
import { Dashboard } from '../../models/dashboard';

@Component({
  imports: [RouterLink],
  selector: 'app-dashboards',
  styleUrl: './dashboards.css',
  templateUrl: './dashboards.html',
})
export class Dashboards implements OnInit {
  private dashboardService = inject(DashboardService);
  dashboard = signal<Dashboard | null>(null);

  ngOnInit(): void {
    this.getDashboards();
  }

  getDashboards() {
    this.dashboardService.getDashboardSummary().subscribe({
      next: (response) => this.dashboard.set(response),
      error: (err) => console.log(err),
    });
  }
}
