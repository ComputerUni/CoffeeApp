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

export const routes: Routes = [
  {
    //UI Routes (UiLayout: Parent Component, Home-Menu: Child Component )
    path: '',
    component: UiLayout,
    children: [
      { path: '', component: Home },
      { path: 'menu', component: Menu },
      { path: 'login', component: Login },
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
    ],
  },
];
