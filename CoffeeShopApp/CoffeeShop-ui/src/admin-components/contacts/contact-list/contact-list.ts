import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ContactService } from '../../../services/contact-service';
import { NotificationService } from '../../../services/notification-service';
import { ContactModel } from '../../../models/contact-model';
import { DatePipe } from '@angular/common';

@Component({
  imports: [RouterLink, DatePipe],
  selector: 'app-contact-list',
  styleUrl: './contact-list.css',
  templateUrl: './contact-list.html',
})
export class ContactList implements OnInit {
  private contactService = inject(ContactService);
  private notify = inject(NotificationService);
  contacts = signal<ContactModel[]>([]);

  ngOnInit(): void {
    this.getContacts();
  }

  getContacts() {
    this.contactService.getAll().subscribe({
      next: (res) => this.contacts.set(res),
      error: (err) => console.error(err),
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.contactService.delete(id).subscribe({
          next: () => {
            (this.contacts.update((list) => list.filter((item) => item.id !== id)),
              this.notify.success('İletişim bilgisi başarıyla silindi.'));
          },
          error: (err) => {
            console.log(err);
            this.notify.error('Silme işlemi sırasında bir hata oluştu.');
          },
        });
      }
    });
  }
}
