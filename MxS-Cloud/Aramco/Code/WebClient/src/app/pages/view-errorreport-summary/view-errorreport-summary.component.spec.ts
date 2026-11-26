import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ViewErrorreportSummaryComponent } from './view-errorreport-summary.component';

describe('ViewErrorreportSummaryComponent', () => {
  let component: ViewErrorreportSummaryComponent;
  let fixture: ComponentFixture<ViewErrorreportSummaryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ViewErrorreportSummaryComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ViewErrorreportSummaryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
