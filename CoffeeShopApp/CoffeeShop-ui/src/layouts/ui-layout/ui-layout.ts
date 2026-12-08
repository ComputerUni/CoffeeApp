import { Component, computed, inject, Input } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { NgPlural } from '@angular/common';
import { toSignal } from '@angular/core/rxjs-interop';
import { filter, map } from 'rxjs';
import { PageHeader } from '../../ui-components/shared/page-header/page-header';
import { ContactInfoService } from '../../services/contact-info-service';
import { Footer } from '../../ui-components/shared/footer/footer';
import { Navbar } from '../../ui-components/shared/navbar/navbar';

@Component({
  imports: [RouterLink, RouterOutlet, NgPlural, RouterLinkActive, PageHeader, Footer, Navbar],
  selector: 'app-ui-layout',
  styleUrl: './ui-layout.css',
  templateUrl: './ui-layout.html',
})
export class UiLayout {
  @Input() title = '';
  @Input() breadcrumb = '';

  private router = inject(Router);
  currentRoute = toSignal(
    this.router.events.pipe(
      filter((e) => e instanceof NavigationEnd),
      map(() => this.router.url),
    ),
  );

  showHeader = computed(() => this.currentRoute() !== '/');

  pageTitle = computed(() => {
    const route = this.currentRoute();
    const titles: Record<string, string> = {
      '/about': 'Hakkımızda',
      '/menu': 'Menü',
      '/service': 'Hizmetler',
      '/reservation': 'Rezervasyon',
      '/testimonial': 'Müşteri Yorumları',
      '/login': 'Giriş Yap',
      '/contact': 'İletişim',
    };
    return titles[route ?? ''] ?? '';
  });
}
