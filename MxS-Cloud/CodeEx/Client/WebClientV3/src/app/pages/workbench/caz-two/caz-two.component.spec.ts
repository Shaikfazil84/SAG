import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CazTwoComponent } from './caz-two.component';

describe('CazTwoComponent', () => {
  let component: CazTwoComponent;
  let fixture: ComponentFixture<CazTwoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CazTwoComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CazTwoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
