import { Component, input, OnInit, output } from '@angular/core';
import { AuthService } from '../../../services/auth.service';
import { CommentService } from '../../../services/comment.service';
import {  Observable, } from 'rxjs';
import { RecipeComment } from '../../../models/recipe.comment.interface';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-comment-add',
  imports: [ReactiveFormsModule,MatIconModule],
  templateUrl: './comment-add.html',
  styleUrl: './comment-add.scss',
})
export class CommentAdd{
  //signals
  recipeId = input<string>('');
  userId = input<string>('');

  refreshComments = output<void>();
  
  //observables
  protected comments$?: Observable<RecipeComment[]>;

  //form
  commentControl = new FormControl();

  constructor(
    protected authService: AuthService,
    protected commentService: CommentService,
  ) {}

  postComment(){
    let content = this.commentControl.value;
    if(content != null && content.length > 5){
      this.commentService.postComment(this.recipeId(),content).subscribe(
        (received) => {
          if(received){
            console.log(`[DEBUG]: Comment ${received}`);
            this.refreshComments.emit();
            this.commentControl.reset();
          }
        }
      )
    }
  }
}
