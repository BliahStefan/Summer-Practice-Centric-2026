import { Component, Input, output, ViewChild } from '@angular/core';
import { RecipeComment } from '../../../models/recipe.comment.interface';
import { AuthService } from '../../../services/auth.service';
import { CommentService } from '../../../services/comment.service';
import { FormsModule, NgModel } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { TimeagoPipe } from 'ngx-timeago'

@Component({
  selector: 'app-comment-part',
  imports: [FormsModule,MatIconModule,TimeagoPipe],
  templateUrl: './comment-part.html',
  styleUrl: './comment-part.scss',
})
export class CommentPart {
  @Input() comment!:RecipeComment;
  
  refreshComments = output<void>();

  isEditing = false;
  editText = '';

  constructor(
    protected authService:AuthService,
    protected commentService:CommentService
  ){
  }

  startEditing(){
        console.log(JSON.stringify(this.comment));

    this.isEditing = true;
    this.editText = this.comment?.content;
  }

  cancelEditing(){
    this.isEditing = false;
  }

  saveEditedComment(editTextModel:NgModel){
    if(editTextModel.invalid){
      editTextModel.control.markAsTouched();
      return;
    }

    this.commentService.editComment(this.comment.id,this.editText).subscribe(
      (received) => {
        this.isEditing = false;
        this.refreshComments.emit();
      }
    )
  }

  deleteComment(){
    this.commentService.deleteComment(this.comment.id).subscribe(
      () => {
        this.refreshComments.emit();
      }
    )
  }

  fixDate(iso:string){
    if(!iso.endsWith('Z')){
      return iso + 'Z';
    }
    return iso;
  }

}
