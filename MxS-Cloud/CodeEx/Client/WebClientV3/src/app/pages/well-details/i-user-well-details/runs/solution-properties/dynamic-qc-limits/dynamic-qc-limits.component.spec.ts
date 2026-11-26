import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DynamicQCLimitsComponent } from './dynamic-qc-limits.component';

describe('DynamicQCLimitsComponent', () => {
  let component: DynamicQCLimitsComponent;
  let fixture: ComponentFixture<DynamicQCLimitsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DynamicQCLimitsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(DynamicQCLimitsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
