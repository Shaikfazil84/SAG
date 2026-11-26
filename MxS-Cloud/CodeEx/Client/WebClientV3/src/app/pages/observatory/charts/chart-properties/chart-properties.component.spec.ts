import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ChartPropertiesComponent } from './chart-properties.component';

describe('ChartPropertiesComponent', () => {
  let component: ChartPropertiesComponent;
  let fixture: ComponentFixture<ChartPropertiesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ChartPropertiesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ChartPropertiesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
