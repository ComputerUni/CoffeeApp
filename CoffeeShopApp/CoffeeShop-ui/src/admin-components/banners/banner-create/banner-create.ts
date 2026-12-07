import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { BannerService } from '../../../services/banner-service';
import { NotificationService } from '../../../services/notification-service';
import { Banner } from '../../../models/banner';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-banner-create',
  styleUrl: './banner-create.css',
  templateUrl: './banner-create.html',
})
export class BannerCreate {
  private bannerService = inject(BannerService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  banner = {} as Banner;

  create() {
    this.bannerService.create(this.banner).subscribe({
      next: (res) => {
        this.notify.success(res || 'Banner başarıyla oluşturuldu.');
        this.router.navigate(['/admin/banners']);
      },
      error: (err) => {
        console.log(err);
        this.notify.handleApiError(err, 'Banner oluşturulurken bir hata oluştu.');
      },
    });
  }
}
