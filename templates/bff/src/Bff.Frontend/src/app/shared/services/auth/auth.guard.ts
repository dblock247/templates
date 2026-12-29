import {DestroyRef, inject, Injectable} from '@angular/core';
import {takeUntilDestroyed} from '@angular/core/rxjs-interop';
import {
  ActivatedRouteSnapshot,
  CanActivate, CanActivateFn, CanDeactivateFn,
  CanMatchFn,
  GuardResult,
  MaybeAsync, RedirectCommand, Router,
  RouterStateSnapshot
} from '@angular/router';
import {PicksComponent} from 'src/app/picks/picks.component';
import {AuthService} from '@services/auth/auth.service';

export const authGuard: CanActivateFn = async () => {
  const response = await fetch('/bff/security/user', {
    credentials: 'include'
  });

  if (response.ok) {
    return true;
  }

  if (response.status === 401) {
    const returnUrl = location.pathname + location.search + location.hash;
    location.replace(
      `/bff/security/login?returnUrl=${encodeURIComponent(returnUrl)}`
    );
  }

  return false;
};
