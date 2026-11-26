import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GridCoordinateSystemComponent } from './grid-coordinate-system.component';

describe('GridCoordinateSystemComponent', () => {
  let component: GridCoordinateSystemComponent;
  let fixture: ComponentFixture<GridCoordinateSystemComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GridCoordinateSystemComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(GridCoordinateSystemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
