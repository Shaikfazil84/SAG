import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WellManagementComponent } from './well-management.component';

describe('WellManagementComponent', () => {
  let component: WellManagementComponent;
  let fixture: ComponentFixture<WellManagementComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WellManagementComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WellManagementComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
