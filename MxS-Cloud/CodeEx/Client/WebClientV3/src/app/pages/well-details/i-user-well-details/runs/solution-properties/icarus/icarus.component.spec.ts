import { ComponentFixture, TestBed } from '@angular/core/testing';

import { IcarusComponent } from './icarus.component';

describe('IcarusComponent', () => {
  let component: IcarusComponent;
  let fixture: ComponentFixture<IcarusComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [IcarusComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(IcarusComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
