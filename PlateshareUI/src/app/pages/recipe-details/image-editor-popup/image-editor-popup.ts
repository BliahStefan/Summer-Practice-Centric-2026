import { Component, computed, inject, ViewChild } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ImageEditor } from '../../../shared/image-editor/image-editor';

@Component({
  selector: 'app-image-editor-popup',
  imports: [MatButtonModule, MatDialogModule, ImageEditor],
  templateUrl: './image-editor-popup.html',
  styleUrl: './image-editor-popup.scss',
})
export class ImageEditorPopup {
  readonly dialogRef = inject(MatDialogRef<string>);
  readonly recipeId = inject<string>(MAT_DIALOG_DATA);

  

  @ViewChild(ImageEditor) imageEditor!: ImageEditor;

  isImageUploaded():boolean{
    return !!this.imageEditor?.isImageLoaded();
  }

  onUploadImage() {
    const upload$ = this.imageEditor.uploadPhoto(this.recipeId);

    if (upload$) {
      upload$.subscribe({
        next: (result) => {
          window.location.reload();
          this.dialogRef.close(result);
        },
        error: (err) => {
          console.error('Upload failed:', err);
        },
      });
    } else {
      this.dialogRef.close();
    }
  }

  onExit() {
    this.dialogRef.close();
  }
}
