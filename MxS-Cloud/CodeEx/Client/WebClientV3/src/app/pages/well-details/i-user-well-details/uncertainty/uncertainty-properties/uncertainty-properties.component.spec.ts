import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UncertaintyPropertiesComponent } from './uncertainty-properties.component';

describe('UncertaintyPropertiesComponent', () => {
  let component: UncertaintyPropertiesComponent;
  let fixture: ComponentFixture<UncertaintyPropertiesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UncertaintyPropertiesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UncertaintyPropertiesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
