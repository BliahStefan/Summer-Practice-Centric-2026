import { Component, inject,ViewChild } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { ImageEditor } from '../../../shared/image-editor/image-editor';

@Component({
  selector: 'app-image-editor-popup',
  imports: [ MatButtonModule,
    MatDialogModule,ImageEditor],
  templateUrl: './image-editor-popup.html',
  styleUrl: './image-editor-popup.scss',
})
export class ImageEditorPopup {
    readonly dialogRef = inject(MatDialogRef<string>);
    readonly recipeId = inject<string>(MAT_DIALOG_DATA);
      
    @ViewChild(ImageEditor) imageEditor!:ImageEditor;

    onUploadImage(){
      this.imageEditor.uploadPhoto(this.recipeId);
      
    }

    onCancel(){
      this.dialogRef.close();
    }
    

}
