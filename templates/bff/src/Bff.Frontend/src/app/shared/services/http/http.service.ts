import {HttpClient, HttpErrorResponse, HttpParams} from '@angular/common/http';
import {inject, Injectable} from '@angular/core';
import {catchError, Observable, throwError} from 'rxjs';
import {ProblemDetails} from './models/problem-details';

@Injectable({
  providedIn: 'root'
})
export class HttpService {
  protected client = inject(HttpClient);
  protected prefix = 'api';

  protected get<T>(url: string): Observable<T> {
    return this.client.get<T>(url)
      .pipe(
        catchError((error) => {
          return throwError(() => error as ProblemDetails);
        })
      );
  }

  protected getAll<T>(url: string, params?: HttpParams): Observable<T> {
    return this.client.get<T>(url, { params: params })
      .pipe(
        catchError((error) => {
          return throwError(() => error as ProblemDetails);
        })
      );
  }

  protected post<T>(url: string, payload: any): Observable<T> {
    return this.client.post<T>(url, payload)
      .pipe(
        catchError((error) => {
          return throwError(() => error as ProblemDetails);
        })
      );
  }

  protected put<T>(url: string, payload: any): Observable<T> {
    return this.client.put<T>(url, payload)
      .pipe(
        catchError((error) => {
          return throwError(() => error as ProblemDetails);
        })
      );
  }

  protected patch<T>(url: string, payload: any): Observable<T> {
    return this.client.patch<T>(url, payload)
      .pipe(
        catchError((error) => {
          return throwError(() => error as ProblemDetails);
        })
      );
  }

  protected delete<T>(url: string): Observable<T> {
    return this.client.delete<T>(url)
      .pipe(
        catchError((error) => {
          return throwError(() => error as ProblemDetails);
        })
      );
  }
}
