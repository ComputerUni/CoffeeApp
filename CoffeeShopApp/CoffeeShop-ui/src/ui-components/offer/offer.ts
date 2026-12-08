import { Component, inject } from '@angular/core';
import { OfferService } from '../../services/offer-service';
import { toSignal } from '@angular/core/rxjs-interop';

@Component({
  imports: [],
  selector: 'app-offer',
  styleUrl: './offer.css',
  templateUrl: './offer.html',
})
export class Offer {
  private offerService = inject(OfferService);
  offers = toSignal(this.offerService.getAll());
}
