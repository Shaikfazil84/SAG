import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PositionAndDCComponent } from './position-and-dc.component';

describe('PositionAndDCComponent', () => {
  let component: PositionAndDCComponent;
  let fixture: ComponentFixture<PositionAndDCComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ PositionAndDCComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PositionAndDCComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
