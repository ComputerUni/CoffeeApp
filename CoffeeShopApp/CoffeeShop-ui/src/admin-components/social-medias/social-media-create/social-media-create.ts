import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { SocialMediaService } from '../../../services/social-media-service';
import { NotificationService } from '../../../services/notification-service';
import { SocialMedia } from '../../../models/social-media';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-social-media-create',
  styleUrl: './social-media-create.css',
  templateUrl: './social-media-create.html',
})
export class SocialMediaCreate {
  private socialMediaService = inject(SocialMediaService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  socialMedia = {} as SocialMedia;

  create() {
    this.socialMediaService.create(this.socialMedia).subscribe({
      next: (res) => {
        this.notify.success(res || 'Sosyal medya bilgisi başarıyla oluşturuldu.');
        this.router.navigate(['/admin/socialMedias']);
      },
      error: (err) => {
        console.log(err);
        this.notify.handleApiError(err, 'Sosyal medya bilgisi oluşturulurken bir hata oluştu.');
      },
    });
  }
}
