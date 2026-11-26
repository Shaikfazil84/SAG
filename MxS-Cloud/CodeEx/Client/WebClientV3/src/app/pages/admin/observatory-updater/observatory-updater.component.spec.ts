import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ObservatoryUpdaterComponent } from './observatory-updater.component';

describe('ObservatoryUpdaterComponent', () => {
  let component: ObservatoryUpdaterComponent;
  let fixture: ComponentFixture<ObservatoryUpdaterComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ObservatoryUpdaterComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ObservatoryUpdaterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
