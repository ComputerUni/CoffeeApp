import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { BannerService } from '../../../services/banner-service';
import { NotificationService } from '../../../services/notification-service';
import { Banner } from '../../../models/banner';

@Component({
  imports: [RouterLink],
  selector: 'app-banner-list',
  styleUrl: './banner-list.css',
  templateUrl: './banner-list.html',
})
export class BannerList implements OnInit {
  private bannerService = inject(BannerService);
  private notify = inject(NotificationService);
  banners = signal<Banner[]>([]);

  ngOnInit(): void {
    this.getBanners();
  }

  getBanners() {
    this.bannerService.getAll().subscribe({
      next: (res) => this.banners.set(res),
      error: (err) => console.error(err),
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.bannerService.delete(id).subscribe({
          next: () => {
            (this.banners.update((list) => list.filter((item) => item.id !== id)),
              this.notify.success('Banner başarıyla silindi.'));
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
