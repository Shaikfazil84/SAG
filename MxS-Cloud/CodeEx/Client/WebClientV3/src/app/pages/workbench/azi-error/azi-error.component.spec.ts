import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AziErrorComponent } from './azi-error.component';

describe('AziErrorComponent', () => {
  let component: AziErrorComponent;
  let fixture: ComponentFixture<AziErrorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ AziErrorComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(AziErrorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
