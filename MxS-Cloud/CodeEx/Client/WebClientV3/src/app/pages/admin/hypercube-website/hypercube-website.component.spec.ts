import { ComponentFixture, TestBed } from '@angular/core/testing';

import { HypercubeWebsiteComponent } from './hypercube-website.component';

describe('HypercubeWebsiteComponent', () => {
  let component: HypercubeWebsiteComponent;
  let fixture: ComponentFixture<HypercubeWebsiteComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HypercubeWebsiteComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(HypercubeWebsiteComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
