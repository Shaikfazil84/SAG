import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ExportTemplateManagerComponent } from './export-template-manager.component';

describe('ExportTemplateManagerComponent', () => {
  let component: ExportTemplateManagerComponent;
  let fixture: ComponentFixture<ExportTemplateManagerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ExportTemplateManagerComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ExportTemplateManagerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
