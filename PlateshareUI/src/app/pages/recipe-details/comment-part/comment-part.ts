import { Component, Input, output } from '@angular/core';
import { RecipeComment } from '../../../models/recipe.comment.interface';
import { AuthService } from '../../../services/auth.service';
import { CommentService } from '../../../services/comment.service';
import { FormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-comment-part',
  imports: [FormsModule,MatIconModule],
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
    this.isEditing = true;
    this.editText = this.comment?.content;
  }

  cancelEditing(){
    this.isEditing = false;
  }

  saveEditedComment(){
    this.commentService.editComment(this.comment.id,this.editText).subscribe(
      (received) => {
        console.log('[DEBUG] Edit comment ',received);
        this.isEditing = false;
        this.refreshComments.emit();
      }
    )
  }

  deleteComment(){
    this.commentService.deleteComment(this.comment.id).subscribe(
      () => {
        console.log('Deleted comment');
        this.refreshComments.emit();
      }
    )
  }

}
