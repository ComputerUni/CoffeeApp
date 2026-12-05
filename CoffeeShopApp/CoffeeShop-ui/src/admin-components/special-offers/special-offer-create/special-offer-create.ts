import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { SpecialOfferService } from '../../../services/special-offer-service';
import { NotificationService } from '../../../services/notification-service';
import { SpecialOffer } from '../../../models/special-offer';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-special-offer-create',
  styleUrl: './special-offer-create.css',
  templateUrl: './special-offer-create.html',
})
export class SpecialOfferCreate {
  private specialOfferService = inject(SpecialOfferService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  specialOffer = {} as SpecialOffer;

  create() {
    this.specialOfferService.create(this.specialOffer).subscribe({
      next: (res) => {
        this.notify.success(res || 'Özel teklif bilgisi başarıyla oluşturuldu.');
        this.router.navigate(['/admin/specialOffers']);
      },
      error: (err) => {
        console.log(err);
        this.notify.error('Özel teklif oluşturulurken bir hata oluştu.');
      },
    });
  }
}
