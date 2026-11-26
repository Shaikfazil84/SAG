import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GlobalRulesComponent } from './global-rules.component';

describe('GlobalRulesComponent', () => {
  let component: GlobalRulesComponent;
  let fixture: ComponentFixture<GlobalRulesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GlobalRulesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(GlobalRulesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
