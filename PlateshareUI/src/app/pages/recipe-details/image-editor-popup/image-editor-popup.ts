import { Component, computed, inject, output, ViewChild } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ImageEditor } from '../../../shared/image-editor/image-editor';

interface ImageEditorData{
  recipeId:string;
  refresh():void;
}

@Component({
  selector: 'app-image-editor-popup',
  imports: [MatButtonModule, MatDialogModule, ImageEditor],
  templateUrl: './image-editor-popup.html',
  styleUrl: './image-editor-popup.scss',
})
export class ImageEditorPopup {
  readonly dialogRef = inject(MatDialogRef<ImageEditorData>);
  readonly data = inject<ImageEditorData>(MAT_DIALOG_DATA);
  

  @ViewChild(ImageEditor) imageEditor!: ImageEditor;

  isImageUploaded():boolean{
    return !!this.imageEditor?.isImageLoaded();
  }

  onUploadImage() {
    const upload$ = this.imageEditor.uploadPhoto(this.data.recipeId);

    if (upload$) {
      upload$.subscribe({
        next: (result) => {
          this.data.refresh();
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
