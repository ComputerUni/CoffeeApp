import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ContactInfoService } from '../../../services/contact-info-service';
import { NotificationService } from '../../../services/notification-service';
import { ContactInfo } from '../../../models/contact-info';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-contact-info-update',
  styleUrl: './contact-info-update.css',
  templateUrl: './contact-info-update.html',
})
export class ContactInfoUpdate implements OnInit {
  private contactInfoService = inject(ContactInfoService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  contactInfo = {} as ContactInfo;

  ngOnInit(): void {
    const rowData = history.state?.contactInfo as ContactInfo | undefined;
    if(!rowData) {
      this.router.navigate(['/admin/contactInfos']);
      return;
    }
    this.contactInfo = {...rowData};
  }

   update(): void {
    this.contactInfoService.update(this.contactInfo).subscribe({
      next: (res) => {
        this.notify.success(res || 'İletişim bilgisi başarıyla güncellendi.');
        this.router.navigate(['/admin/contactInfos']);
      },
      error: (err) => {
        console.log(err);
        this.notify.error('İletişim bilgisi güncellenirken bir hata oluştu.');
      },
    });
  }
}
