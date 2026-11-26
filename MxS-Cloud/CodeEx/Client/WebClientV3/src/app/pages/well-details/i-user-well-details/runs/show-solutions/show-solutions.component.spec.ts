import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShowSolutionsComponent } from './show-solutions.component';

describe('ShowSolutionsComponent', () => {
  let component: ShowSolutionsComponent;
  let fixture: ComponentFixture<ShowSolutionsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ShowSolutionsComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ShowSolutionsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
