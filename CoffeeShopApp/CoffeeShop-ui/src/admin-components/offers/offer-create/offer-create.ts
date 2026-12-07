import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { OfferService } from '../../../services/offer-service';
import { NotificationService } from '../../../services/notification-service';
import { Offer } from '../../../models/offer';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-offer-create',
  styleUrl: './offer-create.css',
  templateUrl: './offer-create.html',
})
export class OfferCreate {
  private offerService = inject(OfferService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  offer = {} as Offer;

  create() {
    this.offerService.create(this.offer).subscribe({
      next: (res) => {
        this.notify.success(res || 'Kampanya bilgisi başarıyla oluşturuldu.');
        this.router.navigate(['/admin/offers']);
      },
      error: (err) => {
        console.log(err);
        this.notify.handleApiError(err, 'Kampanya bilgisi oluşturulurken bir hata oluştu.');
      },
    });
  }
}
