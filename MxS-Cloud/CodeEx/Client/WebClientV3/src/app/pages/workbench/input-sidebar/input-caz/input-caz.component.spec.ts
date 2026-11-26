import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InputCazComponent } from './input-caz.component';

describe('InputCazComponent', () => {
  let component: InputCazComponent;
  let fixture: ComponentFixture<InputCazComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ InputCazComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InputCazComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
