import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WbChartPropertiesComponent } from './wb-chart-properties.component';

describe('WbChartPropertiesComponent', () => {
  let component: WbChartPropertiesComponent;
  let fixture: ComponentFixture<WbChartPropertiesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ WbChartPropertiesComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WbChartPropertiesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
