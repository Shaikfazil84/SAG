import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CacheManagerComponent } from './cache-manager.component';

describe('CacheManagerComponent', () => {
  let component: CacheManagerComponent;
  let fixture: ComponentFixture<CacheManagerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CacheManagerComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CacheManagerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
