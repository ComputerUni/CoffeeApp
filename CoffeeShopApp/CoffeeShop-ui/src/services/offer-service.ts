import { HttpClient } from '@angular/common/http';
import { inject, Injectable, Service } from '@angular/core';
import { Offer } from '../models/offer';

@Injectable({
  providedIn: 'root',
})
export class OfferService {
  baseUrl = 'https://localhost:7250/api/offers/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<Offer[]>(this.baseUrl);
  }

  create(model: Offer) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<Offer>(this.baseUrl + id);
  }

  update(model: Offer) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }
}
