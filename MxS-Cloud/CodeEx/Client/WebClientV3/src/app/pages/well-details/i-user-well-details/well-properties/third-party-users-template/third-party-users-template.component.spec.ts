import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ThirdPartyUsersTemplateComponent } from './third-party-users-template.component';

describe('ThirdPartyUsersTemplateComponent', () => {
  let component: ThirdPartyUsersTemplateComponent;
  let fixture: ComponentFixture<ThirdPartyUsersTemplateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ThirdPartyUsersTemplateComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ThirdPartyUsersTemplateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
