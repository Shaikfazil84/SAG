import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BgsWebsiteComponent } from './bgs-website.component';

describe('BgsWebsiteComponent', () => {
  let component: BgsWebsiteComponent;
  let fixture: ComponentFixture<BgsWebsiteComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BgsWebsiteComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(BgsWebsiteComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
