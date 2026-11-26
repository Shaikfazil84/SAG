import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WellPropertiesComponent } from './well-properties.component';

describe('WellPropertiesComponent', () => {
  let component: WellPropertiesComponent;
  let fixture: ComponentFixture<WellPropertiesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WellPropertiesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WellPropertiesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
