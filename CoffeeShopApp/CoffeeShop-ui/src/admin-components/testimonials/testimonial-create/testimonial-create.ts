import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TestimonialService } from '../../../services/testimonial-service';
import { Router, RouterLink } from '@angular/router';
import { NotificationService } from '../../../services/notification-service';
import { Testimonial } from '../../../models/testimonial';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-testimonial-create',
  styleUrl: './testimonial-create.css',
  templateUrl: './testimonial-create.html',
})
export class TestimonialCreate {
  private testimonialService = inject(TestimonialService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  testimonial = {} as Testimonial;

  create() {
    this.testimonialService.create(this.testimonial).subscribe({
      next: (res) => {
        this.notify.success(res || 'Kullanıcı yorumu başarıyla oluşturuldu.');
        this.router.navigate(['/admin/testimonials']);
      },
      error: (err) => {
        console.log(err);
        this.notify.error('Kullanıcı yorumu oluşturulurken bir hata oluştu.');
      },
    });
  }
}
