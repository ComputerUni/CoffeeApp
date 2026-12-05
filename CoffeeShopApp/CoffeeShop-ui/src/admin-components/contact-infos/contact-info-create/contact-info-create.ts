import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ContactInfoService } from '../../../services/contact-info-service';
import { NotificationService } from '../../../services/notification-service';
import { ContactInfo } from '../../../models/contact-info';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-contact-info-create',
  styleUrl: './contact-info-create.css',
  templateUrl: './contact-info-create.html',
})
export class ContactInfoCreate {
  private contactInfoService = inject(ContactInfoService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  contactInfo = {} as ContactInfo;

  create() {
    this.contactInfoService.create(this.contactInfo).subscribe({
      next: (res) => {
        this.notify.success(res || 'İletişim bilgisi başarıyla oluşturuldu.');
        this.router.navigate(['/admin/contactInfos']);
      },
      error: (err) => {
        console.log(err);
        this.notify.error('İletişim bilgisi oluşturulurken bir hata oluştu.');
      },
    });
  }
}
