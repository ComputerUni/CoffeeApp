import { Component, computed, inject } from '@angular/core';
import { ContactInfoService } from '../../../services/contact-info-service';
import { toSignal } from '@angular/core/rxjs-interop';
import { SocialMediaService } from '../../../services/social-media-service';
import { WorkingHourService } from '../../../services/working-hour-service';
import { FormsModule } from '@angular/forms';
import { SubscriberService } from '../../../services/subscriber-service';
import { Subscriber } from '../../../models/subscriber';
import { NotificationService } from '../../../services/notification-service';
import { Router } from '@angular/router';

@Component({
  imports: [FormsModule],
  selector: 'app-footer',
  styleUrl: './footer.css',
  templateUrl: './footer.html',
})
export class Footer {
  private contactInfoService = inject(ContactInfoService);
  private socialMediaService = inject(SocialMediaService);
  private workingHourService = inject(WorkingHourService);
  private subscriberService = inject(SubscriberService);
  private notify = inject(NotificationService);
  private router = inject(Router);
  private contactInfos = toSignal(this.contactInfoService.getAll());
  contactInfo = computed(() => this.contactInfos()?.[0]);
  private socialMedias = toSignal(this.socialMediaService.getAll());
  private workingHours = toSignal(this.workingHourService.getAll());

  subscriber = { isSpecialOffer: false } as Subscriber;

  create() {
    this.subscriber.isSpecialOffer = false;
    this.subscriberService.create(this.subscriber).subscribe({
      next: (res) => {
        this.notify.success(res || 'Bültenimize başarılı bir şekilde abone oldunuz.');
        this.subscriber = { isSpecialOffer: false } as Subscriber;
      },
      error: (err) => {
        console.error(err);
        this.notify.handleApiError(err, 'Bültene abone olurken bir hata meydana geldi');
      },
    });
  }
}
