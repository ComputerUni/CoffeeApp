import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { SpecialOfferService } from '../../services/special-offer-service';
import { PageHeader } from '../shared/page-header/page-header';

@Component({
  imports: [PageHeader],
  selector: 'app-reservation',
  styleUrl: './reservation.css',
  templateUrl: './reservation.html',
})
export class Reservation {
  private specialOfferService = inject(SpecialOfferService);
  specialOffers = toSignal(this.specialOfferService.getAll());
  specialOffer = computed(() => this.specialOffers()[0]);
}
