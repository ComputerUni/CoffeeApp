import { Component, computed, inject } from '@angular/core';
import { AboutService } from '../../services/about-service';
import { toSignal } from '@angular/core/rxjs-interop';

@Component({
  imports: [],
  selector: 'app-about',
  styleUrl: './about.css',
  templateUrl: './about.html',
})
export class About {
  private aboutService = inject(AboutService);
  private abouts = toSignal(this.aboutService.getAll());
  about = computed(() => this.abouts()[0]);
}
