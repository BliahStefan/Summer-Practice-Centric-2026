import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';

interface DeleteData{
  title:string;
  description:string;
  onYesClick():void;
}

@Component({
  selector: 'app-delete-popup',
  imports: [MatDialogModule,MatButtonModule],
  templateUrl: './delete-popup.html',
  styleUrl: './delete-popup.scss',
})
export class DeletePopup {
  readonly dialogRef = inject(MatDialogRef<DeleteData>);
  readonly data = inject<DeleteData>(MAT_DIALOG_DATA);


  onNoClick(){
    this.dialogRef.close();
  }
}


