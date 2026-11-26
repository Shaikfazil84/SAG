import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InsiteConnectionInfoComponent } from './insite-connection-info.component';

describe('InsiteConnectionInfoComponent', () => {
  let component: InsiteConnectionInfoComponent;
  let fixture: ComponentFixture<InsiteConnectionInfoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ InsiteConnectionInfoComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InsiteConnectionInfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
