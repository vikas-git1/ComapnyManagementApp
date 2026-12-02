
import { Routes } from '@angular/router';
import { CompanyList } from './components/company-list/company-list';
import { CompanyCreate } from './components/company-create/company-create';
import { CompanyEdit } from './components/company-edit/company-edit';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'companies',
    pathMatch: 'full'
  },
  {
    path: 'companies',
    component: CompanyList
  },
  {
    path: 'companies/create',
    component: CompanyCreate
  },
  {
    path: 'companies/edit/:id',
    component: CompanyEdit
  }
];
