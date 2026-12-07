import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SocialMediaService } from '../../../services/social-media-service';
import { NotificationService } from '../../../services/notification-service';
import { SocialMedia } from '../../../models/social-media';

@Component({
  imports: [RouterLink],
  selector: 'app-social-media-list',
  styleUrl: './social-media-list.css',
  templateUrl: './social-media-list.html',
})
export class SocialMediaList implements OnInit {
  private socialMediaService = inject(SocialMediaService);
  private notify = inject(NotificationService);
  socialMedias = signal<SocialMedia[]>([]);

  ngOnInit(): void {
    this.getSocialMedias();
  }

  getSocialMedias() {
    this.socialMediaService.getAll().subscribe({
      next: (res) => this.socialMedias.set(res),
      error: (err) => console.error(err),
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.socialMediaService.delete(id).subscribe({
          next: () => {
            this.socialMedias.update((list) => list.filter((item) => item.id !== id));
            this.notify.success('Sosyal medya bilgisi başarıyla silindi.');
          },
          error: (err) => {
            console.error(err);
            this.notify.handleApiError(err, 'Silme işi sırasında bir hata oluştu.');
          },
        });
      }
    });
  }
}
