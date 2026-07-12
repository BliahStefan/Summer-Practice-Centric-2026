import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Subject, tap } from 'rxjs';
import { RecipePhoto } from '../models/recipe.photo.interface';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class PhotoService {
    private readonly apiUrl = `${environment.apiUrl}/api/File`;

    constructor(private readonly http: HttpClient) {}

    //TODO
    uploadPhoto(){

    }

    
    getPhotos(){
        return this.http.get<RecipePhoto[]>(this.apiUrl);
    }

}