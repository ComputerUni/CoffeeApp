import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { About } from '../models/about';

@Injectable({
  providedIn: 'root',
})
export class AboutService {
  baseUrl = 'https://localhost:7250/api/abouts/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<About[]>(this.baseUrl);
  }

  create(model: About) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<About>(this.baseUrl + id);
  }

  update(model: About) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }
}
