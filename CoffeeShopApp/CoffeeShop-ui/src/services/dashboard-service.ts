import { HttpClient } from '@angular/common/http';
import { inject, Injectable, Service } from '@angular/core';
import { Dashboard } from '../models/dashboard';

@Injectable({
  providedIn: 'root',
})
export class DashboardService {
  baseUrl = 'https://localhost:7250/api/dashboards/';
  private http = inject(HttpClient);

  getDashboardSummary() {
    return this.http.get<Dashboard>(this.baseUrl);
  }
}
