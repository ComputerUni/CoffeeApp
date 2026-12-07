import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { WorkingHourService } from '../../../services/working-hour-service';
import { NotificationService } from '../../../services/notification-service';
import { WorkingHour } from '../../../models/working-hour';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-working-hour-update',
  styleUrl: './working-hour-update.css',
  templateUrl: './working-hour-update.html',
})
export class WorkingHourUpdate implements OnInit {
  private workingHourService = inject(WorkingHourService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  workingHour = {} as WorkingHour;

  ngOnInit(): void {
    const rowData = history.state?.workingHour as WorkingHour | undefined;
    if (!rowData) {
      this.router.navigate(['/admin/workingHours']);
      return;
    }
    this.workingHour = { ...rowData };
  }

  update(): void {
    this.workingHourService.update(this.workingHour).subscribe({
      next: (res) => {
        this.notify.success(res || 'Çalışma saati bilgisi başarıyla güncellendi.');
        this.router.navigate(['/admin/workingHours']);
      },
      error: (err) => {
        console.log(err);
        this.notify.handleApiError(err, 'Çalışma saati güncellenirken bir hata oluştu.');
      },
    });
  }
}
