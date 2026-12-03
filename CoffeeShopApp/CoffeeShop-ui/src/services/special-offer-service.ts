import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { SpecialOffer } from '../models/special-offer';

@Injectable({
  providedIn: 'root',
})
export class SpecialOfferService {
  baseUrl = 'https://localhost:7250/api/specialOffers/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<SpecialOffer[]>(this.baseUrl);
  }

  create(model: SpecialOffer) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<SpecialOffer>(this.baseUrl + id);
  }

  update(model: SpecialOffer) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }
}
