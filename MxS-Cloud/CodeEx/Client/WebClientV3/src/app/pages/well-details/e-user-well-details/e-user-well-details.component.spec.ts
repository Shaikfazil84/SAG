import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EUserWellDetailsComponent } from './e-user-well-details.component';

describe('EUserWellDetailsComponent', () => {
  let component: EUserWellDetailsComponent;
  let fixture: ComponentFixture<EUserWellDetailsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EUserWellDetailsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EUserWellDetailsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
