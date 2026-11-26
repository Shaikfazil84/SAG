import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ErrorSummaryChartsComponent } from './error-summary-charts.component';

describe('ErrorSummaryChartsComponent', () => {
  let component: ErrorSummaryChartsComponent;
  let fixture: ComponentFixture<ErrorSummaryChartsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ErrorSummaryChartsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ErrorSummaryChartsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
