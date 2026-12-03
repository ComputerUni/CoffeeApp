import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Testimonial } from '../models/testimonial';

@Injectable({
  providedIn: 'root',
})
export class TestimonialService {
  baseUrl = 'https://localhost:7250/api/testimonials/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<Testimonial[]>(this.baseUrl);
  }

  create(model: Testimonial) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<Testimonial>(this.baseUrl + id);
  }

  update(model: Testimonial) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }
}
