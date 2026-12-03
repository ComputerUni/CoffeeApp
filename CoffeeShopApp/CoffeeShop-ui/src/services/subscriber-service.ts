import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Subscriber } from '../models/subscriber';

@Injectable({
  providedIn: 'root',
})
export class SubscriberService {
  baseUrl = 'https://localhost:7250/api/subscribers/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<Subscriber[]>(this.baseUrl);
  }

  create(model: Subscriber) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<Subscriber>(this.baseUrl + id);
  }

  update(model: Subscriber) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }
}
