import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ContactInfo } from '../models/contact-info';

@Injectable({
  providedIn: 'root',
})
export class ContactInfoService {
  baseUrl = 'https://localhost:7250/api/contactInfos/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<ContactInfo[]>(this.baseUrl);
  }

  create(model: ContactInfo) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<ContactInfo>(this.baseUrl + id);
  }

  update(model: ContactInfo) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }
}
