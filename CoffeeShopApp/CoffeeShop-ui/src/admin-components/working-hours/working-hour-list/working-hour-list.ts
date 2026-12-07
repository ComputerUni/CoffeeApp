import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { WorkingHourService } from '../../../services/working-hour-service';
import { NotificationService } from '../../../services/notification-service';
import { WorkingHour } from '../../../models/working-hour';

@Component({
  imports: [RouterLink],
  selector: 'app-working-hour-list',
  styleUrl: './working-hour-list.css',
  templateUrl: './working-hour-list.html',
})
export class WorkingHourList implements OnInit {
  private workingHourService = inject(WorkingHourService);
  private notify = inject(NotificationService);
  workingHours = signal<WorkingHour[]>([]);

  ngOnInit(): void {
    this.getWorkingHours();
  }

  getWorkingHours() {
    this.workingHourService.getAll().subscribe({
      next: (res) => this.workingHours.set(res),
      error: (err) => console.error(err),
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.workingHourService.delete(id).subscribe({
          next: () => {
            this.workingHours.update((list) => list.filter((item) => item.id !== id));
            this.notify.success('Çalışma saatleri bilgisi başarıyla silindi.');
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
