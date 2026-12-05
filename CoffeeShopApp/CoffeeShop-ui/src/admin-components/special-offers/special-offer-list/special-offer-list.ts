import { Component, inject, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { SpecialOfferService } from '../../../services/special-offer-service';
import { NotificationService } from '../../../services/notification-service';
import { SpecialOffer } from '../../../models/special-offer';

@Component({
  imports: [RouterLink],
  selector: 'app-special-offer-list',
  styleUrl: './special-offer-list.css',
  templateUrl: './special-offer-list.html',
})
export class SpecialOfferList implements OnInit {
  private specialOfferService = inject(SpecialOfferService);
  private notify = inject(NotificationService);
  specialOffers = signal<SpecialOffer[]>([]);

  ngOnInit(): void {
    this.getSpecialOffers();
  }

  getSpecialOffers() {
    this.specialOfferService.getAll().subscribe({
      next: (res) => this.specialOffers.set(res),
      error: (err) => console.error(err),
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.specialOfferService.delete(id).subscribe({
          next: () => {
            this.specialOffers.update((list) => list.filter((item) => item.id !== id));
            this.notify.success('Özel teklif bilgisi başarıyla silindi.');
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
