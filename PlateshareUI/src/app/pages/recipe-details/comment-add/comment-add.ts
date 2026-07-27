import { Component, input, OnInit, output } from '@angular/core';
import { AuthService } from '../../../services/auth.service';
import { CommentService } from '../../../services/comment.service';
import {  Observable, } from 'rxjs';
import { RecipeComment } from '../../../models/recipe.comment.interface';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-comment-add',
  imports: [ReactiveFormsModule,MatIconModule],
  templateUrl: './comment-add.html',
  styleUrl: './comment-add.scss',
})
export class CommentAdd implements OnInit{
  //signals
  recipeId = input<string>('');
  userId = input<string>('');

  refreshComments = output<void>();
  
  //observables
  protected comments$?: Observable<RecipeComment[]>;

  //form
  commentControl!:FormControl 

  ngOnInit(): void {
      this.commentControl = new FormControl('',
        [
          Validators.required,
          Validators.minLength(5),
          Validators.maxLength(300)
        ]

      )
  }

  constructor(
    protected authService: AuthService,
    protected commentService: CommentService,
  ) {}

  postComment(){
    
      if(this.commentControl.invalid){
        this.commentControl.markAsTouched();
        return;
      }

      let content = this.commentControl.value;

      this.commentService.postComment(this.recipeId(),content).subscribe(
        (received) => {
          if(received){
            this.refreshComments.emit();
            this.commentControl.reset();
          }
        }
      )
    }
  
}
