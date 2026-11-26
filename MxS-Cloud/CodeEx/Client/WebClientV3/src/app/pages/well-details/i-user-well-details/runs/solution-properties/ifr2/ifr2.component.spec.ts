import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Ifr2Component } from './ifr2.component';

describe('Ifr2Component', () => {
  let component: Ifr2Component;
  let fixture: ComponentFixture<Ifr2Component>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [Ifr2Component]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(Ifr2Component);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
