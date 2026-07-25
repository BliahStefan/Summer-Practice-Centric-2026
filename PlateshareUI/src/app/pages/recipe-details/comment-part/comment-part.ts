import { Component, Input } from '@angular/core';
import { RecipeComment } from '../../../models/recipe.comment.interface';
import { AuthService } from '../../../services/auth.service';
import { CommentService } from '../../../services/comment.service';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-comment-part',
  imports: [FormsModule],
  templateUrl: './comment-part.html',
  styleUrl: './comment-part.scss',
})
export class CommentPart {
  @Input() comment!:RecipeComment;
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

}
