import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ContactModel } from '../models/contact-model';
import { ReplyContact } from '../models/reply-contact';

@Injectable({
  providedIn: 'root',
})
export class ContactService {
  baseUrl = 'https://localhost:7250/api/contacts/';
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<ContactModel[]>(this.baseUrl);
  }

  create(model: ContactModel) {
    return this.http.post(this.baseUrl, model, { responseType: 'text' });
  }

  update(model: ContactModel) {
    return this.http.put(this.baseUrl, model, { responseType: 'text' });
  }

  getById(id: number) {
    return this.http.get<ContactModel>(this.baseUrl + id);
  }

  delete(id: number) {
    return this.http.delete(this.baseUrl + id, { responseType: 'text' });
  }

  reply(model: ReplyContact) {
    return this.http.post(`${this.baseUrl}reply`, model, { responseType: 'text' });
  }
}
