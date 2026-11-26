import { ComponentFixture, TestBed } from '@angular/core/testing';

import { QcLimitsComponent } from './qc-limits.component';

describe('QcLimitsComponent', () => {
  let component: QcLimitsComponent;
  let fixture: ComponentFixture<QcLimitsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [QcLimitsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(QcLimitsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
