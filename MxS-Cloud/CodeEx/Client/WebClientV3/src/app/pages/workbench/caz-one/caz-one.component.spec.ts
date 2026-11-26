import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CazOneComponent } from './caz-one.component';

describe('CazOneComponent', () => {
  let component: CazOneComponent;
  let fixture: ComponentFixture<CazOneComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CazOneComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CazOneComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
