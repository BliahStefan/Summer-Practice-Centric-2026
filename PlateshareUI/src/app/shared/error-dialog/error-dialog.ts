import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';

interface ErrorData{
  title:string,
  description:string
}

@Component({
  selector: 'app-error-dialog',
  imports: [ 
    MatButtonModule,
    MatDialogModule
  ],
  templateUrl: './error-dialog.html',
  styleUrl: './error-dialog.scss',
})
export class ErrorDialog {
  readonly dialogRef = inject(MatDialogRef<ErrorDialog>);
  readonly data = inject<ErrorData>(MAT_DIALOG_DATA);

  onNoClick(){
    this.dialogRef.close();
  }
}
