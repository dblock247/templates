import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { routes } from './app.routes';
import { HttpEvent, HttpEventType, HttpHandlerFn, HttpRequest, provideHttpClient, withInterceptors } from "@angular/common/http";
import { Observable, tap } from "rxjs";

function requestInterceptors(request: HttpRequest<any>, next: HttpHandlerFn): Observable<HttpEvent<any>> {
  const req = request.clone({
    headers: request.headers
      .set('X-CSRF', '1')
  });

  return next(req).pipe(
    tap({
      next: (event: HttpEvent<any>) => { },
      error: (event: HttpEvent<any>) => { }
    })
  );
}

export const appConfig: ApplicationConfig = {
  providers: [provideBrowserGlobalErrorListeners()
    , provideRouter(routes, withComponentInputBinding())
    , provideHttpClient(withInterceptors([requestInterceptors]))]
};
