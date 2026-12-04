import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AboutService } from '../../../services/about-service';
import { NotificationService } from '../../../services/notification-service';
import { About } from '../../../models/about';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-about-update',
  styleUrl: './about-update.css',
  templateUrl: './about-update.html',
})
export class AboutUpdate implements OnInit {
  private aboutService = inject(AboutService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  about: About = {} as About;

  ngOnInit(): void {
    const rowData = history.state?.about as About | undefined;
    if (!rowData) {
      this.router.navigate(['/admin/abouts']);
      return;
    }
    this.about = { ...rowData };
  }

  update(): void {
    this.aboutService.update(this.about).subscribe({
      next: (res) => {
        this.notify.success(res || 'Hakkımda başarıyla güncellendi.');
        this.router.navigate(['/admin/abouts']);
      },
      error: (err) => {
        console.error(err);
        this.notify.error('Hakkımda güncellenirken bir hata oluştu.');
      },
    });
  }
}
