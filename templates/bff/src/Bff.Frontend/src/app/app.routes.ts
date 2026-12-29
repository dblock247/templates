import { Routes } from '@angular/router';
import {HomeComponent} from './home/home.component';
import {PicksComponent} from './picks/picks.component';
import {WeekComponent} from './week/week.component';
import {authGuard} from '@services/auth/auth.guard';
import {LogoutComponent} from 'src/app/logout/logout.component';

export const routes: Routes = [
  {
    path: '',
    // pathMatch: 'full',
    // redirectTo: 'home'
    component: HomeComponent,
    canMatch: [authGuard]
  },
  {
    path: 'home',
    component: HomeComponent,
    canMatch: [authGuard]
  },
  {
    path: 'logged-out',
    component: LogoutComponent
  },
  {
    path: 'picks/:id',
    component: PicksComponent,
    canMatch: [authGuard]
  },
  {
    path: 'weeks/:id',
    component: WeekComponent,
    canMatch: [authGuard]
  }
];
