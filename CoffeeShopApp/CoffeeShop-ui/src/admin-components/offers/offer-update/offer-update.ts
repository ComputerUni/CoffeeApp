import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { OfferService } from '../../../services/offer-service';
import { NotificationService } from '../../../services/notification-service';
import { Offer } from '../../../models/offer';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-offer-update',
  styleUrl: './offer-update.css',
  templateUrl: './offer-update.html',
})
export class OfferUpdate implements OnInit {
  private offerService = inject(OfferService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  offer = {} as Offer;

  ngOnInit(): void {
    const rowData = history.state?.offer as Offer | undefined;
    if (!rowData) {
      this.router.navigate(['/admin/offers']);
      return;
    }
    this.offer = { ...rowData };
  }

  update(): void {
    this.offerService.update(this.offer).subscribe({
      next: (res) => {
        this.notify.success(res || 'Kampanya bilgisi başarıyla güncellendi.');
        this.router.navigate(['/admin/offers']);
      },
      error: (err) => {
        console.log(err);
        this.notify.handleApiError(err, 'Kampanya bilgisi güncellenirken bir hata oluştu.');
      },
    });
  }
}
