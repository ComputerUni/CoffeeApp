import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { WorkingHour } from '../models/working-hour';

@Injectable({
  providedIn: 'root',
})
export class WorkingHourService {
  baseUrl = 'https://localhost:7250/api/workingHours/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<WorkingHour[]>(this.baseUrl);
  }

  create(model: WorkingHour) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<WorkingHour>(this.baseUrl + id);
  }

  update(model: WorkingHour) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }
}
