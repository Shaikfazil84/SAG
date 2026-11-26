import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MultiWellIfr1Component } from './multi-well-ifr1.component';

describe('MultiWellIfr1Component', () => {
  let component: MultiWellIfr1Component;
  let fixture: ComponentFixture<MultiWellIfr1Component>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MultiWellIfr1Component]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MultiWellIfr1Component);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
