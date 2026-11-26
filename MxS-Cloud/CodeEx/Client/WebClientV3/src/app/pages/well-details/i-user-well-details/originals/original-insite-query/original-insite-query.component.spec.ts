import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InsiteQueryComponent } from './insite-query.component';

describe('InsiteQueryComponent', () => {
  let component: InsiteQueryComponent;
  let fixture: ComponentFixture<InsiteQueryComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InsiteQueryComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(InsiteQueryComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
