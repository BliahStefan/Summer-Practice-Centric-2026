import { Injectable } from '@angular/core';
import { Recipe } from '../models/recipe.interface';
import jsPDF from 'jspdf';

@Injectable({
  providedIn: 'root'
})
export class PdfGeneratorService {
    generatePDF(recipe: Recipe): void {
        const doc = new jsPDF();
        
        let y = 20;
        doc.setFontSize(16);
        doc.text(recipe.recipeName, 14, y);
        
        y += 12;
        doc.setFontSize(14);
        doc.text('Ingredients', 14, y);
        
        y += 8;
        doc.setFontSize(11);
        recipe.recipeIngredients.forEach(ingredient => {
            if(ingredient.measurementUnit.toString() !== "Count")
                doc.text(`- ${ingredient.quantity} ${ingredient.measurementUnit} ${ingredient.name}`,14,y)
            else
                doc.text(`- ${ingredient.quantity} ${ingredient.name}`,14,y)
            y += 7;
        });

        y += 6;
        doc.setFontSize(14);
        doc.text('Instructions', 14, y);
        
        y += 8;
        const splitInstructions = doc.splitTextToSize(recipe.instructions, 180);
        doc.text(splitInstructions, 14, y);

        const filename = `${recipe.recipeName.toLowerCase().replace(/\s+/g, '-')}.pdf`;
        doc.save(filename);
    }
}
