import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EUserDashboardComponent } from './e-user-dashboard.component';

describe('EUserDashboardComponent', () => {
  let component: EUserDashboardComponent;
  let fixture: ComponentFixture<EUserDashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EUserDashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EUserDashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
