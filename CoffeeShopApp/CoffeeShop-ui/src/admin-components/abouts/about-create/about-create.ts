import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AboutService } from '../../../services/about-service';
import { NotificationService } from '../../../services/notification-service';
import { About } from '../../../models/about';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-about-create',
  styleUrl: './about-create.css',
  templateUrl: './about-create.html',
})
export class AboutCreate {
  private aboutService = inject(AboutService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  about: About = {} as About;

  create() {
    this.aboutService.create(this.about).subscribe({
      next: (res) => {
        this.notify.success(res || 'Hakkımda başarıyla oluşturuldu.');
        this.router.navigate(['/admin/abouts']);
      },
      error: (err) => {
        console.log(err);
        this.notify.error('Hakkımda oluşturulurken bir hata oluştu.');
      },
    });
  }
}
