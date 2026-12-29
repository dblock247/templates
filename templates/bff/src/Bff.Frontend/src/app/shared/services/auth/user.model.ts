import {HttpParams} from '@angular/common/http';
import {Observable} from 'rxjs';
import {HttpService} from 'src/app/shared/services/http/http.service';
import {Pick} from 'src/app/shared/services/picks/models';

export class User extends HttpService {
  constructor() {
    super();

    this.prefix = 'api'
  }
}
