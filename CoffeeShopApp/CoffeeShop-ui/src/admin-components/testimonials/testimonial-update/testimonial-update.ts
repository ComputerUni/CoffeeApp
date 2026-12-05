import { Component, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { NotificationService } from '../../../services/notification-service';
import { TestimonialService } from '../../../services/testimonial-service';
import { Testimonial } from '../../../models/testimonial';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-testimonial-update',
  styleUrl: './testimonial-update.css',
  templateUrl: './testimonial-update.html',
})
export class TestimonialUpdate implements OnInit {
  private testimonialService = inject(TestimonialService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  testimonial = {} as Testimonial;

  ngOnInit(): void {
    const rowData = history.state?.testimonial as Testimonial | undefined;
    if (!rowData) {
      this.router.navigate(['/admin/testimonials']);
      return;
    }
    this.testimonial = { ...rowData };
  }

  update(): void {
    this.testimonialService.update(this.testimonial).subscribe({
      next: (res) => {
        this.notify.success(res || 'Kullanıcı yorumu başarıyla güncellendi.');
        this.router.navigate(['/admin/testimonials']);
      },
      error: (err) => {
        console.log(err);
        this.notify.error('Kullanıcı yorumu güncellenirken bir hata oluştu.');
      },
    });
  }
}
