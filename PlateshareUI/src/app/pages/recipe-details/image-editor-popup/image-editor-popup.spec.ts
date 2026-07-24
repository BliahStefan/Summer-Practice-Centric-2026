import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ImageEditorPopup } from './image-editor-popup';

describe('ImageEditorPopup', () => {
  let component: ImageEditorPopup;
  let fixture: ComponentFixture<ImageEditorPopup>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ImageEditorPopup],
    }).compileComponents();

    fixture = TestBed.createComponent(ImageEditorPopup);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
