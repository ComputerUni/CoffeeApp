import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { SocialMediaService } from '../../../services/social-media-service';
import { NotificationService } from '../../../services/notification-service';
import { SocialMedia } from '../../../models/social-media';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-social-media-update',
  styleUrl: './social-media-update.css',
  templateUrl: './social-media-update.html',
})
export class SocialMediaUpdate implements OnInit {
  private socialMediaService = inject(SocialMediaService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  socialMedia = {} as SocialMedia;

  ngOnInit(): void {
    const rowData = history.state?.socialMedia as SocialMedia | undefined;
    if (!rowData) {
      this.router.navigate(['/admin/socialMedias']);
      return;
    }
    this.socialMedia = { ...rowData };
  }

  update(): void {
    this.socialMediaService.update(this.socialMedia).subscribe({
      next: (res) => {
        this.notify.success(res || 'Sosyal medya bilgisi başarıyla güncellendi.');
        this.router.navigate(['/admin/socialMedias']);
      },
      error: (err) => {
        console.log(err);
        this.notify.handleApiError(err, 'Sosyal medya bilgisi güncellenirken bir hata oluştu.');
      },
    });
  }
}
