import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AboutService } from '../../../services/about-service';
import { NotificationService } from '../../../services/notification-service';
import { About } from '../../../models/about';

@Component({
  imports: [RouterLink],
  selector: 'app-about-list',
  styleUrl: './about-list.css',
  templateUrl: './about-list.html',
})
export class AboutList implements OnInit {
  private aboutService = inject(AboutService);
  private notify = inject(NotificationService);
  abouts = signal<About[]>([]);

  ngOnInit(): void {
    this.getAbouts();
  }

  getAbouts() {
    this.aboutService.getAll().subscribe({
      next: (response) => this.abouts.set(response),
      error: (err) => console.log(err),
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.aboutService.delete(id).subscribe({
          next: () => {
            this.abouts.update((list) => list.filter((item) => item.id !== id));
            this.notify.success('Hakkımda başarıyla silindi');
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
