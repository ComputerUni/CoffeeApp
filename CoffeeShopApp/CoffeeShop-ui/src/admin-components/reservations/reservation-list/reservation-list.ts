import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ReservationService } from '../../../services/reservation-service';
import { NotificationService } from '../../../services/notification-service';
import { Reservations } from '../../../models/reservations';
import { ReservationStatus, ReservationStatusLabel } from '../../../enums/reservation-status';

@Component({
  imports: [RouterLink],
  selector: 'app-reservation-list',
  styleUrl: './reservation-list.css',
  templateUrl: './reservation-list.html',
})
export class ReservationList implements OnInit {
  private reservationService = inject(ReservationService);
  private notify = inject(NotificationService);
  reservations = signal<Reservations[]>([]);
  ReservationStatus = ReservationStatus;
  statusLabels = ReservationStatusLabel;

  ngOnInit(): void {
    this.getReservations();
  }

  getReservations() {
    this.reservationService.getAll().subscribe({
      next: (res) => this.reservations.set(res),
      error: (err) => console.error(err),
    });
  }

  changeStatus(id: number, status: ReservationStatus) {
    this.reservationService.changeStatus(id, status).subscribe({
      next: (res) => {
        this.notify.success(res || 'Rezervasyon durumu güncellendi.');
        this.reservations.update((list) =>
          list.map((item) => (item.id === id ? { ...item, ReservationStatus: status } : item)),
        );
      },
      error: (err) => {
        console.log(err);
        this.notify.error('Durum güncellenirken bir hata oluştu.');
      },
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.reservationService.delete(id).subscribe({
          next: () => {
            this.reservations.update((list) => list.filter((item) => item.id !== id));
            this.notify.success('Rezervasyon bilgisi başarıyla silindi.');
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
