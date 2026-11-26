import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MagneticReferenceComponent } from './magnetic-reference.component';

describe('MagneticReferenceComponent', () => {
  let component: MagneticReferenceComponent;
  let fixture: ComponentFixture<MagneticReferenceComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MagneticReferenceComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(MagneticReferenceComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
