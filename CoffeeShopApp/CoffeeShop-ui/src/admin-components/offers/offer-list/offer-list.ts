import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { OfferService } from '../../../services/offer-service';
import { NotificationService } from '../../../services/notification-service';
import { Offer } from '../../../models/offer';

@Component({
  imports: [RouterLink],
  selector: 'app-offer-list',
  styleUrl: './offer-list.css',
  templateUrl: './offer-list.html',
})
export class OfferList implements OnInit {
  private offerService = inject(OfferService);
  private notify = inject(NotificationService);
  offers = signal<Offer[]>([]);

  ngOnInit(): void {
    this.getOffers();
  }

  getOffers() {
    this.offerService.getAll().subscribe({
      next: (res) => this.offers.set(res),
      error: (err) => console.error(err),
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.offerService.delete(id).subscribe({
          next: () => {
            this.offers.update((list) => list.filter((item) => item.id !== id));
            this.notify.success('Kampanya bilgisi başarıyla silindi.');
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
