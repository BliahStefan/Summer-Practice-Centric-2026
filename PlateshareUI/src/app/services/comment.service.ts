import { HttpClient } from '@angular/common/http';
import { Injectable,} from '@angular/core';
import { environment } from '../../environments/environment.development';
import { RecipeComment } from '../models/recipe.comment.interface';

@Injectable({
  providedIn: 'root'
})
export class CommentService {
  private readonly apiUrl = `${environment.apiUrl}/api/Comment`;
  
  constructor(private readonly http:HttpClient){}  

  getRecipeComments(recipeId:string){
    return this.http.get<RecipeComment[]>(`${this.apiUrl}/recipe/${recipeId}`,{withCredentials:true});
  }

  postComment(recipeId:string,content:string){
    return this.http.post<RecipeComment>(`${this.apiUrl}`, {recipeId:recipeId,content:content}, { withCredentials: true })
  }

  editComment(commentId:string,content:string){
    return this.http.post<RecipeComment>(`${this.apiUrl}`, {commentId:commentId,content:content}, { withCredentials: true })
  }

  deleteComment(commentId:string){
    return this.http.delete<void>(`${this.apiUrl}/${commentId}`,{withCredentials:true});
  }
  
}
