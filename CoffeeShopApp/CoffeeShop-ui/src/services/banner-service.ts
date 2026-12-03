import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Banner } from '../models/banner';

@Injectable({
  providedIn: 'root',
})
export class BannerService {
  baseUrl = 'https://localhost:7250/api/banners/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<Banner[]>(this.baseUrl);
  }

  create(model: Banner) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<Banner>(this.baseUrl + id);
  }

  update(model: Banner) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }
}
