import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RunPropertiesComponent } from './run-properties.component';

describe('RunPropertiesComponent', () => {
  let component: RunPropertiesComponent;
  let fixture: ComponentFixture<RunPropertiesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ RunPropertiesComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RunPropertiesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
