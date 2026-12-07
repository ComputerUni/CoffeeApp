import { toSignal } from '@angular/core/rxjs-interop';
import { BannerService } from './../../services/banner-service';
import { Component, inject } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-carousel',
  styleUrl: './carousel.css',
  templateUrl: './carousel.html',
})
export class Carousel {
  private bannerService = inject(BannerService);
  banners = toSignal(this.bannerService.getAll());
}
