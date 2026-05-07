import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PublicSubmit } from './public-submit';

describe('PublicSubmit', () => {
  let component: PublicSubmit;
  let fixture: ComponentFixture<PublicSubmit>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PublicSubmit],
    }).compileComponents();

    fixture = TestBed.createComponent(PublicSubmit);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
