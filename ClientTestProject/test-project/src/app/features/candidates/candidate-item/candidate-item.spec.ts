import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CandidateItem } from './candidate-item';

describe('CandidateItem', () => {
  let component: CandidateItem;
  let fixture: ComponentFixture<CandidateItem>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CandidateItem],
    }).compileComponents();

    fixture = TestBed.createComponent(CandidateItem);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
