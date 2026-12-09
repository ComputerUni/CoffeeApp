import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { SpecialOfferService } from '../../services/special-offer-service';
import { PageHeader } from '../shared/page-header/page-header';
import { FormsModule } from '@angular/forms';
import { ReservationService } from '../../services/reservation-service';
import { NotificationService } from '../../services/notification-service';
import { Router } from '@angular/router';
import { Reservations } from '../../models/reservations';

@Component({
  imports: [PageHeader, FormsModule],
  selector: 'app-reservation',
  styleUrl: './reservation.css',
  templateUrl: './reservation.html',
})
export class Reservation {
  private specialOfferService = inject(SpecialOfferService);
  specialOffers = toSignal(this.specialOfferService.getAll());
  specialOffer = computed(() => this.specialOffers()?.[0]);
  private reservationService = inject(ReservationService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  reservation = {} as Reservations;

  create() {
    this.reservationService.create(this.reservation).subscribe({
      next: (res) => {
        this.notify.success(res || 'Rezervasyonunuz başarılı şekilde oluşturuldu.');
        this.router.navigate(['/']);
      },
      error: (err) => {
        console.log(err);
        this.notify.handleApiError(err, 'Rezervasyonunuz oluşturulurken bir hata meydana geldi.');
      },
    });
  }
}
