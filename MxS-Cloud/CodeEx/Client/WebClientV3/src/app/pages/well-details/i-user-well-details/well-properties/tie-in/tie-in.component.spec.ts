import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TieInComponent } from './tie-in.component';

describe('TieInComponent', () => {
  let component: TieInComponent;
  let fixture: ComponentFixture<TieInComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TieInComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(TieInComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
