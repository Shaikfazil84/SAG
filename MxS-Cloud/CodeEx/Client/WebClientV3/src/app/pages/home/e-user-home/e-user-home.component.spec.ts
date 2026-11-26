import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EUserHomeComponent } from './e-user-home.component';

describe('EUserHomeComponent', () => {
  let component: EUserHomeComponent;
  let fixture: ComponentFixture<EUserHomeComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [EUserHomeComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EUserHomeComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
