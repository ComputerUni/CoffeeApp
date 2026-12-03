import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Service } from '../models/service';

@Injectable({
  providedIn: 'root',
})
export class ServiceService {
  baseUrl = 'https://localhost:7250/api/services/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<Service[]>(this.baseUrl);
  }

  create(model: Service) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<Service>(this.baseUrl + id);
  }

  update(model: Service) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }
}
