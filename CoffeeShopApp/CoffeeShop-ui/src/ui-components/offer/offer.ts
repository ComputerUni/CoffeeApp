import { Component, inject } from '@angular/core';
import { OfferService } from '../../services/offer-service';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { NotificationService } from '../../services/notification-service';
import { Subscriber } from '../../models/subscriber';
import { SubscriberService } from '../../services/subscriber-service';

@Component({
  imports: [FormsModule],
  selector: 'app-offer',
  styleUrl: './offer.css',
  templateUrl: './offer.html',
})
export class Offer {
  private offerService = inject(OfferService);
  private notify = inject(NotificationService);
  private subscriberService = inject(SubscriberService);
  private router = inject(Router);
  offers = toSignal(this.offerService.getAll());

  subscriber = { isSpecialOffer: true } as Subscriber;

  create() {
    this.subscriber.isSpecialOffer = true;
    this.subscriberService.create(this.subscriber).subscribe({
      next: (res) => {
        this.notify.success(res || '%50 Pazar özel teklifi için kaydınız başarıyla alındı.');
        this.subscriber = { isSpecialOffer: true } as Subscriber;
      },
      error: (err) => {
        console.error(err);
        this.notify.handleApiError(err, 'Özel teklif kaydı oluşturulurken bir hata meydana geldi');
      },
    });
  }
}
