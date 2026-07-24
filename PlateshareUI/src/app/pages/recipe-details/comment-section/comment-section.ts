import { Component, input, OnInit } from '@angular/core';
import { AuthService } from '../../../services/auth.service';
import { CommentService } from '../../../services/comment.service';
import { BehaviorSubject, Observable, shareReplay, switchMap } from 'rxjs';
import { AsyncPipe } from '@angular/common';
import { RecipeComment } from '../../../models/recipe.comment.interface';
import { CommentPart } from '../comment-part/comment-part';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-comment-section',
  imports: [AsyncPipe,CommentPart,ReactiveFormsModule],
  templateUrl: './comment-section.html',
  styleUrl: './comment-section.scss',
})
export class CommentSection implements OnInit {
  //signals
  recipeId = input<string>('');
  userId = input<string>('');

  //observables
  protected comments$?: Observable<RecipeComment[]>;
  private refreshComments$ = new BehaviorSubject<void>(undefined);

  //form
  commentControl = new FormControl('Type your comment here');

  ngOnInit(): void {
    this.comments$ = this.refreshComments$.pipe(
      switchMap(() => this.commentService.getRecipeComments(this.recipeId())),
      shareReplay(1),
    );
  } 

  constructor(
    protected authService: AuthService,
    protected commentService: CommentService,
  ) {}

 
}
