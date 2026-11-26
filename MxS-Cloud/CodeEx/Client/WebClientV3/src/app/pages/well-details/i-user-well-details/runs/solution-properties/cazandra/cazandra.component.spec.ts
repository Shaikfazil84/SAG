import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CazandraComponent } from './cazandra.component';

describe('CazandraComponent', () => {
  let component: CazandraComponent;
  let fixture: ComponentFixture<CazandraComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [CazandraComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(CazandraComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
