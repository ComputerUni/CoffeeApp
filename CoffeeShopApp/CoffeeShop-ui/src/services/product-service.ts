import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Product } from '../models/product';

@Injectable({
  providedIn: 'root',
})
export class ProductService {
  baseUrl: 'https://localhost:7250/api/products/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<Product[]>(this.baseUrl);
  }

  create(model: Product) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<Product>(this.baseUrl + id);
  }

  update(model: Product) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }
}
