import { TestBed } from '@angular/core/testing';

import { PickService } from 'src/app/shared/services/picks/pick.service';

describe('PickServiceService', () => {
  let service: PickService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(PickService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
