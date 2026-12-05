import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ServiceService } from '../../../services/service-service';
import { NotificationService } from '../../../services/notification-service';
import { Service } from '../../../models/service';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-service-update',
  styleUrl: './service-update.css',
  templateUrl: './service-update.html',
})
export class ServiceUpdate implements OnInit {
  private serviceService = inject(ServiceService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  service: Service = {} as Service;

  ngOnInit(): void {
    const rowData = history.state?.service as Service | undefined;
    if (!rowData) {
      this.router.navigate(['/admin/services']);
      return;
    }
    this.service = { ...rowData };
  }

  update(): void {
    this.serviceService.update(this.service).subscribe({
      next: (res) => {
        this.notify.success(res || 'Hizmet kaydı başarıyla güncellendi.');
        this.router.navigate(['/admin/services']);
      },
      error: (err) => {
        console.error(err);
        this.notify.error('Hizmet kaydı güncellenirken bir hata oluştu.');
      },
    });
  }
}
