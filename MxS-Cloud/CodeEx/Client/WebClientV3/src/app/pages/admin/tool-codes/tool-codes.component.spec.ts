import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ToolCodesComponent } from './tool-codes.component';

describe('ToolCodesComponent', () => {
  let component: ToolCodesComponent;
  let fixture: ComponentFixture<ToolCodesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ToolCodesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ToolCodesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
