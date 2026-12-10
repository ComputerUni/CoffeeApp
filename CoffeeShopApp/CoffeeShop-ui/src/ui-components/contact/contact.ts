import { ContactModel } from '../../models/contact-model';
import { Component, computed, inject } from '@angular/core';
import { ContactInfoService } from '../../services/contact-info-service';
import { toSignal } from '@angular/core/rxjs-interop';
import { PageHeader } from '../shared/page-header/page-header';
import { FormsModule } from '@angular/forms';
import { ContactService } from '../../services/contact-service';
import { NotificationService } from '../../services/notification-service';
import { Router } from '@angular/router';
import { DomSanitizer } from '@angular/platform-browser';

@Component({
  imports: [FormsModule],
  selector: 'app-contact',
  styleUrl: './contact.css',
  templateUrl: './contact.html',
})
export class Contact {
  private contactInfoService = inject(ContactInfoService);
  private contactInfos = toSignal(this.contactInfoService.getAll());
  contactInfo = computed(() => this.contactInfos()?.[0]);
  private sanitizer = inject(DomSanitizer);
  safeMapUrl = computed(() =>
    this.sanitizer.bypassSecurityTrustResourceUrl(this.contactInfo()?.mapUrl ?? ''),
  );

  private contactService = inject(ContactService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  contact = {} as ContactModel;

  create() {
    this.contactService.create(this.contact).subscribe({
      next: (res) => {
        this.notify.success(
          res ||
            'İletiniz başarılı bir şekilde gönderilmiştir en yakın sürede mail adresinizden dönüş yapılacaktır.',
        );
        this.router.navigate(['/contact']);
      },
      error: (err) => {
        console.log(err);
        this.notify.handleApiError(err, 'İletiniz gönderilirken bir hata oluştu.');
      },
    });
  }
}
