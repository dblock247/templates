import { Injectable } from "@angular/core";
import {Observable} from 'rxjs';
import {HttpService} from 'src/app/shared/services/http/http.service';
import {HttpParams} from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class AuthService extends HttpService {
  constructor() {
    super();

    this.prefix = 'bff'
  }

  login(params?: HttpParams) : Observable<boolean> {
    console.log("Posting to bff");
    return this.post<boolean>(`${this.prefix}/security/login`, { });
  }
}
