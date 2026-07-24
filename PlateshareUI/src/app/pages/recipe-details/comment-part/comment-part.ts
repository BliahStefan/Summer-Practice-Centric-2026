import { Component, Input } from '@angular/core';
import { RecipeComment } from '../../../models/recipe.comment.interface';
import { AuthService } from '../../../services/auth.service';
import { FormGroup } from '@angular/forms';
import { CommentService } from '../../../services/comment.service';

@Component({
  selector: 'app-comment-part',
  imports: [],
  templateUrl: './comment-part.html',
  styleUrl: './comment-part.scss',
})
export class CommentPart {
  @Input() comment:RecipeComment | null = null;
  isEditing = false;
  editText = '';

  constructor(
    protected authService:AuthService,
    protected commentService:CommentService
  ){}

  



  




}
