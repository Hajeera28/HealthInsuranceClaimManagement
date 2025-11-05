import { TestBed } from '@angular/core/testing';

import { ClaimofficerService } from './claimofficer.service';

describe('ClaimofficerService', () => {
  let service: ClaimofficerService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ClaimofficerService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
