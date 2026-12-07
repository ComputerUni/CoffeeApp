import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Category } from '../models/category';

@Injectable({
  providedIn: 'root',
})
export class CategoryService {
  baseUrl = 'https://localhost:7250/api/categories/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<Category[]>(this.baseUrl);
  }

  create(model: Category) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<Category>(this.baseUrl + id);
  }

  update(model: Category) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }

  getWithProducts(){
    return this.http.get<Category[]>(`${this.baseUrl}with-products`);
  }
}
