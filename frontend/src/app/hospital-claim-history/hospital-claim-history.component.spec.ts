import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HospitalClaimHistoryComponent } from './hospital-claim-history.component';

describe('HospitalClaimHistoryComponent', () => {
  let component: HospitalClaimHistoryComponent;
  let fixture: ComponentFixture<HospitalClaimHistoryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HospitalClaimHistoryComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(HospitalClaimHistoryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
