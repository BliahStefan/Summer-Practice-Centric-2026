import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Subject, tap } from 'rxjs';
import { RecipePhoto } from '../models/recipe.photo.interface';

@Injectable({
  providedIn: 'root'
})
export class PhotoService {
    private readonly apiUrl = 'https://localhost:7294/api/File';

    constructor(private readonly http: HttpClient) {}

    //TODO
    uploadPhoto(){

    }

    
    getPhotos(){
        return this.http.get<RecipePhoto[]>(this.apiUrl);
    }

}