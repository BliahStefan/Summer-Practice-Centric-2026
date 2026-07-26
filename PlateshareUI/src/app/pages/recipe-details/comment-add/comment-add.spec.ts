import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CommentAdd } from './comment-add';

describe('CommentAdd', () => {
  let component: CommentAdd;
  let fixture: ComponentFixture<CommentAdd>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CommentAdd],
    }).compileComponents();

    fixture = TestBed.createComponent(CommentAdd);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
