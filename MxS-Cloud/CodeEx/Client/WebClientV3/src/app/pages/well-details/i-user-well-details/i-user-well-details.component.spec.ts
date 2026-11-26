import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IUserWellDetailsComponent } from './i-user-well-details.component';

describe('IUserWellDetailsComponent', () => {
  let component: IUserWellDetailsComponent;
  let fixture: ComponentFixture<IUserWellDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [IUserWellDetailsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(IUserWellDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
