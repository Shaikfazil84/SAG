import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UserStateManagementComponent } from './user-state-management.component';

describe('UserStateManagementComponent', () => {
  let component: UserStateManagementComponent;
  let fixture: ComponentFixture<UserStateManagementComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UserStateManagementComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(UserStateManagementComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
