import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IUserHomeComponent } from './i-user-home.component';

describe('IUserHomeComponent', () => {
  let component: IUserHomeComponent;
  let fixture: ComponentFixture<IUserHomeComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [IUserHomeComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(IUserHomeComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
