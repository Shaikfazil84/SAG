import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShowRunsComponent } from './show-runs.component';

describe('ShowRunsComponent', () => {
  let component: ShowRunsComponent;
  let fixture: ComponentFixture<ShowRunsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ShowRunsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShowRunsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
