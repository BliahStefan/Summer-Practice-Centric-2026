import { Component, input, OnInit, output } from '@angular/core';
import { AuthService } from '../../../services/auth.service';
import { CommentService } from '../../../services/comment.service';
import { BehaviorSubject, Observable, shareReplay, switchMap } from 'rxjs';
import { RecipeComment } from '../../../models/recipe.comment.interface';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-comment-add',
  imports: [ReactiveFormsModule],
  templateUrl: './comment-add.html',
  styleUrl: './comment-add.scss',
})
export class CommentAdd{
  //signals
  recipeId = input<string>('');
  userId = input<string>('');

  commentPosted = output<void>();
  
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
            this.commentPosted.emit();
          }
        }
      )
    }
  }
}
