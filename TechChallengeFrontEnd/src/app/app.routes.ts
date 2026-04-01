import { Routes } from '@angular/router';
import { AddressList } from './features/addresses/address-list/address-list';
import { AddressForm } from './features/addresses/address-form/address-form';
import { LoginPage } from './features/auth/login-page/login-page';
import { CountriesPage } from './features/admin/countries-page/countries-page';
import { CitiesPage } from './features/admin/cities-page/cities-page';
import { roleGuard } from './core/guards/role-guard';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'addresses'
  },
  {
    path: 'addresses',
    component: AddressList
  },
  {
    path: 'login',
    component: LoginPage
  },
  {
    path: 'addresses/new',
    component: AddressForm,
    canActivate: [roleGuard(['admin', 'user'])]
  },
  {
    path: 'addresses/:id/edit',
    component: AddressForm,
    canActivate: [roleGuard(['admin', 'user'])]
  },
  {
    path: 'admin/cities',
    component: CitiesPage,
    canActivate: [roleGuard(['admin'])]
  },
  {
    path: 'admin/countries',
    component: CountriesPage,
    canActivate: [roleGuard(['admin'])]
  },
  {
    path: '**',
    redirectTo: 'addresses'
  }
];
