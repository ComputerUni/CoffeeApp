import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TestimonialService } from '../../../services/testimonial-service';
import { NotificationService } from '../../../services/notification-service';
import { Testimonial } from '../../../models/testimonial';

@Component({
  imports: [RouterLink],
  selector: 'app-testimonial-list',
  styleUrl: './testimonial-list.css',
  templateUrl: './testimonial-list.html',
})
export class TestimonialList implements OnInit {
  private testimonialService = inject(TestimonialService);
  private notify = inject(NotificationService);
  testimonials = signal<Testimonial[]>([]);

  ngOnInit(): void {
    this.getTestimonials();
  }

  getTestimonials() {
    this.testimonialService.getAll().subscribe({
      next: (res) => this.testimonials.set(res),
      error: (err) => console.error(err),
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.testimonialService.delete(id).subscribe({
          next: () => {
            this.testimonials.update((list) => list.filter((item) => item.id !== id));
            this.notify.success('Kullanıcı yorumu başarıyla silindi.');
          },
          error: (err) => {
            console.error(err);
            this.notify.error('Silme işlemi sırasında bir hata oluştu.');
          },
        });
      }
    });
  }
}
