import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, from } from 'rxjs';
import { RecipePhoto } from '../models/recipe.photo.interface';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class PhotoService {
  private readonly apiUrl = `${environment.apiUrl}/api/File`;

  constructor(private readonly http: HttpClient) {}

  
  uploadPhoto(photo: File, recipeId: string): Observable<RecipePhoto> {
    const formData = new FormData();
    formData.append('Photo', photo);       
    formData.append('RecipeId', recipeId);  

   
    return this.http.post<RecipePhoto>(`${this.apiUrl}/upload`, formData, {
      withCredentials: true
    });
  }

  getRecipePhotos(recipeId:string){
    return this.http.get<RecipePhoto[]>(`${this.apiUrl}/recipe/${recipeId}`);
  }

  getPhotos(): Observable<RecipePhoto[]> {
    return this.http.get<RecipePhoto[]>(this.apiUrl);
  }

  getPhotoIds():Observable<{Id:string}[]>{
    return this.http.get<{Id:string}[]>(`${this.apiUrl}?$select=Id`);
  }

  deletePhoto(photoId:string){
    return this.http.delete<boolean>(`${this.apiUrl}/${photoId}`);
  }


  isValidImage(file: File, maxMb = 10): boolean {
    const isImage = file.type.startsWith('image/');
    const underLimit = file.size <= maxMb * 1024 * 1024;
    return isImage && underLimit;
  }


  readAsDataUrl(file: File): Observable<string> {
    return from(new Promise<string>((resolve, reject) => {
      const reader = new FileReader();
      reader.onload = () => resolve(reader.result as string);
      reader.onerror = () => reject(reader.error);
      reader.readAsDataURL(file);
    }));
  }
}