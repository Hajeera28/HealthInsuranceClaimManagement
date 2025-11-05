import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ClaimofficerComponent } from './claimofficer.component';

describe('ClaimofficerComponent', () => {
  let component: ClaimofficerComponent;
  let fixture: ComponentFixture<ClaimofficerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ClaimofficerComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ClaimofficerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
