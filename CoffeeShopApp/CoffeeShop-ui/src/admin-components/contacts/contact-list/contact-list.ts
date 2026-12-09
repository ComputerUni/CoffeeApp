import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ContactService } from '../../../services/contact-service';
import { NotificationService } from '../../../services/notification-service';
import { ContactModel } from '../../../models/contact-model';
import { DatePipe } from '@angular/common';
import { ReplyContact } from '../../../models/reply-contact';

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
  reply = {} as ReplyContact;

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

  openReplyModal(model: ContactModel) {
    if (model.isReplied) {
      this.notify.viewReplyModal(model.name, model.subject, model.message, model.adminReply ?? '');
      return;
    }

    this.notify.openReplyModal(model.name, model.subject, model.message).then((result) => {
      const adminReply = result.value?.trim();
      if (!result.isConfirmed || !adminReply) return;

      this.reply = { id: model.id, adminReply };

      this.contactService.reply(this.reply).subscribe({
        next: (res) => {
          this.updateContact(model.id, { isReplied: true, adminReply, repliedAt: new Date() });
          this.notify.success(res || 'Yanıt başarıyla gönderildi.');
        },
        error: (err) => this.notify.handleApiError(err, 'Yanıt gönderilirken bir hata oluştu.'),
      });
    });
  }

  private updateContact(id: number, changes: Partial<ContactModel>) {
    this.contacts.update((list) => list.map((c) => (c.id === id ? { ...c, ...changes } : c)));
  }
}
