import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InputAziErrorComponent } from './input-azi-error.component';

describe('InputAziErrorComponent', () => {
  let component: InputAziErrorComponent;
  let fixture: ComponentFixture<InputAziErrorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ InputAziErrorComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InputAziErrorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
