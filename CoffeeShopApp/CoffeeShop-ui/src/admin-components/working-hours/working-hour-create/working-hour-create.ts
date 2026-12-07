import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { WorkingHourService } from '../../../services/working-hour-service';
import { NotificationService } from '../../../services/notification-service';
import { WorkingHour } from '../../../models/working-hour';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-working-hour-create',
  styleUrl: './working-hour-create.css',
  templateUrl: './working-hour-create.html',
})
export class WorkingHourCreate {
  private workingHourService = inject(WorkingHourService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  workingHour = {} as WorkingHour;

  create() {
    this.workingHourService.create(this.workingHour).subscribe({
      next: (res) => {
        this.notify.success(res || 'Çalışma saati bilgisi başarıyla oluşturuldu.');
        this.router.navigate(['/admin/workingHours']);
      },
      error: (err) => {
        console.log(err);
        this.notify.handleApiError(err, 'Çalışma saati oluşturulurken bir hata oluştu.');
      },
    });
  }
}
