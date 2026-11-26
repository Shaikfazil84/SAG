import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ImportTemplateManagerComponent } from './import-template-manager.component';

describe('ImportTemplateManagerComponent', () => {
  let component: ImportTemplateManagerComponent;
  let fixture: ComponentFixture<ImportTemplateManagerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ImportTemplateManagerComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ImportTemplateManagerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
