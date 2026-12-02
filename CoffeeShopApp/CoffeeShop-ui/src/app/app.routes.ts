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
    ],
  },
];
