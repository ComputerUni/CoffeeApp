import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ContactInfoService } from '../../../services/contact-info-service';
import { NotificationService } from '../../../services/notification-service';
import { ContactInfo } from '../../../models/contact-info';

@Component({
  imports: [RouterLink],
  selector: 'app-contact-info-list',
  styleUrl: './contact-info-list.css',
  templateUrl: './contact-info-list.html',
})
export class ContactInfoList implements OnInit {
  private contactInfoService = inject(ContactInfoService);
  private notify = inject(NotificationService);
  contactInfos = signal<ContactInfo[]>([]);

  ngOnInit(): void {
    this.getContactInfos();
  }

  getContactInfos() {
    this.contactInfoService.getAll().subscribe({
      next: (res) => this.contactInfos.set(res),
      error: (err) => console.log(err),
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.contactInfoService.delete(id).subscribe({
          next: () => {
            this.contactInfos.update((list) => list.filter((item) => item.id !== id));
            this.notify.success('İletişim bilgisi başarıyla silindi.');
          },
          error: (err) => {
            console.error(err);
            this.notify.error('Silme işlemi sırasında bir hata oluştu.');
          },
        });
      }
    });
  }
}
