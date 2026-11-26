import { ComponentFixture, TestBed } from '@angular/core/testing';

import { UndoSaveComponent } from './undo-save.component';

describe('UndoSaveComponent', () => {
  let component: UndoSaveComponent;
  let fixture: ComponentFixture<UndoSaveComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [UndoSaveComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(UndoSaveComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
