import { Component, inject } from '@angular/core';
import { ServiceService } from '../../../services/service-service';
import { NotificationService } from '../../../services/notification-service';
import { Router, RouterLink } from '@angular/router';
import { Service } from '../../../models/service';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-service-create',
  styleUrl: './service-create.css',
  templateUrl: './service-create.html',
})
export class ServiceCreate {
  private serviceService = inject(ServiceService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  service: Service = {} as Service;

  create() {
    this.serviceService.create(this.service).subscribe({
      next: (res) => {
        this.notify.success(res || 'Hizmet kaydı başarıyla oluşturuldu.');
        this.router.navigate(['/admin/services']);
      },
      error: (err) => {
        console.log(err);
        this.notify.error('Hizmet kaydı oluşturulurken bir hata oluştu.');
      },
    });
  }
}
