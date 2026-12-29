import {HttpParams} from '@angular/common/http';
import {Injectable, OnInit} from '@angular/core';
import {Observable} from 'rxjs';
import { Pick } from '@services/picks/models';
import {HttpService} from '@services/http/http.service';

@Injectable({
  providedIn: 'root'
})
export class PickService extends HttpService {

  constructor() {
    super();

    this.prefix = 'weeklypicks'
  }

  // getPick(id: string) : Observable<Models> {
  //   return this.get<Models>(`${this.prefix}/v1/picks/${id}`);
  // }

  getPicks(params?: HttpParams) : Observable<Map<string, Pick[]>> {
    return this.getAll<Map<string, Pick[]>>(`${this.prefix}/v1/pick`);
  }
}
