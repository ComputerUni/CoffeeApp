import { Component, effect, inject } from '@angular/core';
import { TestimonialService } from '../../services/testimonial-service';
import { toSignal } from '@angular/core/rxjs-interop';

@Component({
  imports: [],
  selector: 'app-testimonial',
  styleUrl: './testimonial.css',
  templateUrl: './testimonial.html',
})
export class Testimonial {
  private testimonialService = inject(TestimonialService);
  testimonials = toSignal(this.testimonialService.getAll(), { initialValue: [] });
}
