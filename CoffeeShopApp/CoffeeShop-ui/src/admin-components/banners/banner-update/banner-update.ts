import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { BannerService } from '../../../services/banner-service';
import { NotificationService } from '../../../services/notification-service';
import { Banner } from '../../../models/banner';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-banner-update',
  styleUrl: './banner-update.css',
  templateUrl: './banner-update.html',
})
export class BannerUpdate implements OnInit {
  private bannerService = inject(BannerService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  banner = {} as Banner;

  ngOnInit(): void {
    const rowData = history.state?.banner as Banner | undefined;
    if (!rowData) {
      this.router.navigate(['/admin/banners']);
      return;
    }
    this.banner = { ...rowData };
  }

  update(): void {
    this.bannerService.update(this.banner).subscribe({
      next: (res) => {
        this.notify.success(res || 'Banner başarıyla güncellendi.');
        this.router.navigate(['/admin/banners']);
      },
      error: (err) => {
        console.log(err);
        this.notify.error('Banner güncellenirken bir hata oluştu.');
      },
    });
  }
}
