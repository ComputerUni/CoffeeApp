import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { SpecialOfferService } from '../../../services/special-offer-service';
import { NotificationService } from '../../../services/notification-service';
import { SpecialOffer } from '../../../models/special-offer';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-special-offer-update',
  styleUrl: './special-offer-update.css',
  templateUrl: './special-offer-update.html',
})
export class SpecialOfferUpdate implements OnInit {
  private specialOfferService = inject(SpecialOfferService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  specialOffer = {} as SpecialOffer;

  ngOnInit(): void {
    const rowData = history.state?.specialOffer as SpecialOffer | undefined;
    if (!rowData) {
      this.router.navigate(['/admin/specialOffers']);
      return;
    }
    this.specialOffer = { ...rowData };
  }

  update(): void {
    this.specialOfferService.update(this.specialOffer).subscribe({
      next: (res) => {
        this.notify.success(res || 'Özel teklif başarıyla güncellendi.');
        this.router.navigate(['/admin/specialOffers']);
      },
      error: (err) => {
        console.error(err);
        this.notify.error('Özel teklif güncellenirken bir hata oluştu.');
      },
    });
  }
}
