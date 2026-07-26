import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CommentPart } from './comment-part';

describe('CommentPart', () => {
  let component: CommentPart;
  let fixture: ComponentFixture<CommentPart>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CommentPart],
    }).compileComponents();

    fixture = TestBed.createComponent(CommentPart);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
