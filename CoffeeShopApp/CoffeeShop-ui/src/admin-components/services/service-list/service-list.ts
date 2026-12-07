import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ServiceService } from '../../../services/service-service';
import { NotificationService } from '../../../services/notification-service';
import { Service } from '../../../models/service';

@Component({
  imports: [RouterLink],
  selector: 'app-service-list',
  styleUrl: './service-list.css',
  templateUrl: './service-list.html',
})
export class ServiceList implements OnInit {
  private serviceService = inject(ServiceService);
  private notify = inject(NotificationService);
  services = signal<Service[]>([]);

  ngOnInit(): void {
    this.getServices();
  }

  getServices() {
    this.serviceService.getAll().subscribe({
      next: (response) => this.services.set(response),
      error: (err) => console.log(err),
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.serviceService.delete(id).subscribe({
          next: () => {
            this.services.update((list) => list.filter((item) => item.id !== id));
            this.notify.success('Hizmet bilgisi başarıyla silindi.');
          },
          error: (err) => {
            console.error(err);
            this.notify.handleApiError(err, 'Silme işlemi sırasında bir hata oluştu.');
          },
        });
      }
    });
  }
}
