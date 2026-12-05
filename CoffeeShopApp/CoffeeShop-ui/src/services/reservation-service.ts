import { ReservationStatus } from './../enums/reservation-status';
import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Reservation } from '../models/reservation';

@Injectable({
  providedIn: 'root',
})
export class ReservationService {
  baseUrl = 'https://localhost:7250/api/reservations/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<Reservation[]>(this.baseUrl);
  }

  create(model: Reservation) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<Reservation>(this.baseUrl + id);
  }

  update(model: Reservation) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }

  changeStatus(id: number, status: ReservationStatus) {
    return this.http.put(this.baseUrl + 'ChangeStatus/' + id + '/' + status, null, {
      responseType: 'text',
    });
  }
}
