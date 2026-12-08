import { Component, computed, inject } from '@angular/core';
import { ContactInfoService } from '../../../services/contact-info-service';
import { toSignal } from '@angular/core/rxjs-interop';
import { SocialMediaService } from '../../../services/social-media-service';
import { WorkingHourService } from '../../../services/working-hour-service';

@Component({
  imports: [],
  selector: 'app-footer',
  styleUrl: './footer.css',
  templateUrl: './footer.html',
})
export class Footer {
  private contactInfoService = inject(ContactInfoService);
  private socialMediaService = inject(SocialMediaService);
  private workingHourService = inject(WorkingHourService);
  private contactInfos = toSignal(this.contactInfoService.getAll());
  contactInfo = computed(() => this.contactInfos()?.[0]);
  private socialMedias = toSignal(this.socialMediaService.getAll());
  private workingHours = toSignal(this.workingHourService.getAll());
}

