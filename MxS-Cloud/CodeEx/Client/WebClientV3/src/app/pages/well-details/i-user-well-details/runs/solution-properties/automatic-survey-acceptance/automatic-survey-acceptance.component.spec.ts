import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AutomaticSurveyAcceptanceComponent } from './automatic-survey-acceptance.component';

describe('AutomaticSurveyAcceptanceComponent', () => {
  let component: AutomaticSurveyAcceptanceComponent;
  let fixture: ComponentFixture<AutomaticSurveyAcceptanceComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [AutomaticSurveyAcceptanceComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(AutomaticSurveyAcceptanceComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
