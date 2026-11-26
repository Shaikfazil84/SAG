import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShowSolutionPropertiesComponent } from './show-solution-properties.component';

describe('ShowSolutionPropertiesComponent', () => {
  let component: ShowSolutionPropertiesComponent;
  let fixture: ComponentFixture<ShowSolutionPropertiesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ShowSolutionPropertiesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ShowSolutionPropertiesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
