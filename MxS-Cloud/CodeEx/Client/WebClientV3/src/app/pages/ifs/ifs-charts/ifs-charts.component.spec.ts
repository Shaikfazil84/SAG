import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IfsChartsComponent } from './ifs-charts.component';

describe('IfsChartsComponent', () => {
  let component: IfsChartsComponent;
  let fixture: ComponentFixture<IfsChartsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [IfsChartsComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(IfsChartsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
