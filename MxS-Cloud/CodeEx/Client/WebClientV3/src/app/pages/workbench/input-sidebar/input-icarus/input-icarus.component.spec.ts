import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InputIcarusComponent } from './input-icarus.component';

describe('InputIcarusComponent', () => {
  let component: InputIcarusComponent;
  let fixture: ComponentFixture<InputIcarusComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ InputIcarusComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InputIcarusComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
