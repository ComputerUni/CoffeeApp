import { Routes } from '@angular/router';
import { Home } from '../ui-components/home/home';
import { Menu } from '../ui-components/menu/menu';
import { UiLayout } from '../layouts/ui-layout/ui-layout';
import { AdminLayout } from '../layouts/admin-layout/admin-layout';
import { CategoryList } from '../admin-components/categories/category-list/category-list';
import { CategoryCreate } from '../admin-components/categories/category-create/category-create';
import { CategoryUpdate } from '../admin-components/categories/category-update/category-update';
import { Login } from '../ui-components/login/login';
import { authGuard } from '../guards/auth-guard';
import { AboutList } from '../admin-components/abouts/about-list/about-list';
import { AboutCreate } from '../admin-components/abouts/about-create/about-create';
import { AboutUpdate } from '../admin-components/abouts/about-update/about-update';
import { BannerList } from '../admin-components/banners/banner-list/banner-list';
import { BannerCreate } from '../admin-components/banners/banner-create/banner-create';
import { BannerUpdate } from '../admin-components/banners/banner-update/banner-update';
import { ServiceList } from '../admin-components/services/service-list/service-list';
import { ServiceCreate } from '../admin-components/services/service-create/service-create';
import { ServiceUpdate } from '../admin-components/services/service-update/service-update';
import { SpecialOfferList } from '../admin-components/special-offers/special-offer-list/special-offer-list';
import { SpecialOfferCreate } from '../admin-components/special-offers/special-offer-create/special-offer-create';
import { SpecialOfferUpdate } from '../admin-components/special-offers/special-offer-update/special-offer-update';
import { ProductList } from '../admin-components/products/product-list/product-list';
import { ProductCreate } from '../admin-components/products/product-create/product-create';
import { ProductUpdate } from '../admin-components/products/product-update/product-update';
import { TestimonialList } from '../admin-components/testimonials/testimonial-list/testimonial-list';
import { TestimonialCreate } from '../admin-components/testimonials/testimonial-create/testimonial-create';
import { TestimonialUpdate } from '../admin-components/testimonials/testimonial-update/testimonial-update';
import { SubscriberList } from '../admin-components/subscribers/subscriber-list/subscriber-list';
import { ContactList } from '../admin-components/contacts/contact-list/contact-list';
import { ReservationList } from '../admin-components/reservations/reservation-list/reservation-list';
import { ContactInfoList } from '../admin-components/contact-infos/contact-info-list/contact-info-list';
import { ContactInfoCreate } from '../admin-components/contact-infos/contact-info-create/contact-info-create';
import { ContactInfoUpdate } from '../admin-components/contact-infos/contact-info-update/contact-info-update';
import { About } from '../ui-components/about/about';
import { Service } from '../ui-components/service/service';
import { OfferList } from '../admin-components/offers/offer-list/offer-list';
import { OfferCreate } from '../admin-components/offers/offer-create/offer-create';
import { OfferUpdate } from '../admin-components/offers/offer-update/offer-update';
import { SocialMediaList } from '../admin-components/social-medias/social-media-list/social-media-list';
import { SocialMediaCreate } from '../admin-components/social-medias/social-media-create/social-media-create';
import { SocialMediaUpdate } from '../admin-components/social-medias/social-media-update/social-media-update';
import { WorkingHourList } from '../admin-components/working-hours/working-hour-list/working-hour-list';
import { WorkingHourCreate } from '../admin-components/working-hours/working-hour-create/working-hour-create';
import { WorkingHourUpdate } from '../admin-components/working-hours/working-hour-update/working-hour-update';
import { Testimonial } from '../ui-components/testimonial/testimonial';
import { Contact } from '../ui-components/contact/contact';
import { Reservation } from '../ui-components/reservation/reservation';
import { Error401 } from '../error-pages/error-401/error-401';
import { Error403 } from '../error-pages/error-403/error-403';
import { Error404 } from '../error-pages/error-404/error-404';
import { Dashboards } from '../admin-components/dashboards/dashboards';

export const routes: Routes = [
  {
    //UI Routes (UiLayout: Parent Component, Home-Menu: Child Component )
    path: '',
    component: UiLayout,
    children: [
      { path: '', component: Home },
      { path: 'menu', component: Menu },
      { path: 'about', component: About },
      { path: 'service', component: Service },
      { path: 'testimonial', component: Testimonial },
      { path: 'reservation', component: Reservation },
      { path: 'contact', component: Contact },
    ],
  },

  //Admin Routes
  {
    path: 'admin',
    component: AdminLayout,
    canActivateChild: [authGuard],
    children: [
      { path: 'categories', component: CategoryList },
      { path: 'categories/create', component: CategoryCreate },
      { path: 'categories/update', component: CategoryUpdate },

      { path: 'abouts', component: AboutList },
      { path: 'abouts/create', component: AboutCreate },
      { path: 'abouts/update', component: AboutUpdate },

      { path: 'banners', component: BannerList },
      { path: 'banners/create', component: BannerCreate },
      { path: 'banners/update', component: BannerUpdate },

      { path: 'services', component: ServiceList },
      { path: 'services/create', component: ServiceCreate },
      { path: 'services/update', component: ServiceUpdate },

      { path: 'specialOffers', component: SpecialOfferList },
      { path: 'specialOffers/create', component: SpecialOfferCreate },
      { path: 'specialOffers/update', component: SpecialOfferUpdate },

      { path: 'products', component: ProductList },
      { path: 'products/create', component: ProductCreate },
      { path: 'products/update', component: ProductUpdate },

      { path: 'testimonials', component: TestimonialList },
      { path: 'testimonials/create', component: TestimonialCreate },
      { path: 'testimonials/update', component: TestimonialUpdate },

      { path: 'subscribers', component: SubscriberList },

      { path: 'contacts', component: ContactList },

      { path: 'contactInfos', component: ContactInfoList },
      { path: 'contactInfos/create', component: ContactInfoCreate },
      { path: 'contactInfos/update', component: ContactInfoUpdate },

      { path: 'reservations', component: ReservationList },

      { path: 'offers', component: OfferList },
      { path: 'offers/create', component: OfferCreate },
      { path: 'offers/update', component: OfferUpdate },

      { path: 'socialMedias', component: SocialMediaList },
      { path: 'socialMedias/create', component: SocialMediaCreate },
      { path: 'socialMedias/update', component: SocialMediaUpdate },

      { path: 'workingHours', component: WorkingHourList },
      { path: 'workingHours/create', component: WorkingHourCreate },
      { path: 'workingHours/update', component: WorkingHourUpdate },

      { path: 'dashboard', component: Dashboards },
    ],
  },

  { path: 'login', component: Login },
  { path: '401', component: Error401 },
  { path: '403', component: Error403 },
  { path: '**', component: Error404 },
];
