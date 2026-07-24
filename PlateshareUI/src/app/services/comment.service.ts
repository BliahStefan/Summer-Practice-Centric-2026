import { HttpClient } from '@angular/common/http';
import { Injectable,} from '@angular/core';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class CommentService {
  private readonly apiUrl = `${environment.apiUrl}/api/Comment`;
  
  constructor(private readonly http:HttpClient){}  

  getRecipeComments(recipeId:string){
    return this.http.get<Comment[]>(`${this.apiUrl}/recipe/${recipeId}`);
  }

  postComment(recipeId:string,content:string){
    return this.http.post<Comment>(`${this.apiUrl}`, {recipeId:recipeId,content:content}, { withCredentials: true })
  }

  editComment(commentId:string,content:string){
    return this.http.post<Comment>(`${this.apiUrl}`, {commentId:commentId,content:content}, { withCredentials: true })
  }

  deleteComment(commentId:string){
    return this.http.delete<void>(`${this.apiUrl}/${commentId}`,{withCredentials:true});
  }
  
}
