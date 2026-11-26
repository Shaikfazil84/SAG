import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IUserDashboardComponent } from './i-user-dashboard.component';

describe('IUserDashboardComponent', () => {
  let component: IUserDashboardComponent;
  let fixture: ComponentFixture<IUserDashboardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [IUserDashboardComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(IUserDashboardComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
