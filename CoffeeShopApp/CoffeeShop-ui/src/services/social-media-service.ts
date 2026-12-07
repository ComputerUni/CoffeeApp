import { HttpClient } from '@angular/common/http';
import { inject, Injectable, Service } from '@angular/core';
import { SocialMedia } from '../models/social-media';

@Injectable({
  providedIn: 'root',
})
export class SocialMediaService {
  baseUrl = 'https://localhost:7250/api/socialMedias/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<SocialMedia[]>(this.baseUrl);
  }

  create(model: SocialMedia) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<SocialMedia>(this.baseUrl + id);
  }

  update(model: SocialMedia) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }
}
