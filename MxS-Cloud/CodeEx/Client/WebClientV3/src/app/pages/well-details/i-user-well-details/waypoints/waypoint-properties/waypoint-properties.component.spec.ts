import { ComponentFixture, TestBed } from '@angular/core/testing';

import { WaypointPropertiesComponent } from './waypoint-properties.component';

describe('WaypointPropertiesComponent', () => {
  let component: WaypointPropertiesComponent;
  let fixture: ComponentFixture<WaypointPropertiesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WaypointPropertiesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(WaypointPropertiesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
