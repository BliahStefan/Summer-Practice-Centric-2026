import { Component, Inject} from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogClose, MatDialogTitle, MatDialogActions, MatDialogContent } from '@angular/material/dialog';
import { RecipeDetailPopupData } from '../../models/recipe-detail-popup-data';
import { MatAnchor } from "@angular/material/button";
import { PdfGeneratorService } from '../../services/pdf-generator.service';
import { MatIcon } from "@angular/material/icon";

@Component({
  selector: 'app-popup',
  imports: [MatDialogTitle, MatDialogActions, MatAnchor, MatDialogContent, MatIcon],
  templateUrl: './popup.html',
  styleUrl: './popup.scss',
})

export class Popup {
  constructor(
    public dialogRef : MatDialogRef<Popup>,
    @Inject(MAT_DIALOG_DATA) public data : RecipeDetailPopupData,
    public pdfService : PdfGeneratorService
  ){}

  onCancel() : void {
    this.dialogRef.close();
  }

  onDownloadPdf() : void {
    this.pdfService.generatePDF(this.data.recipe);
  }
}
