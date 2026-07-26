import { HttpClient } from '@angular/common/http';
import { Injectable, computed, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { AuthResponse } from '../models/auth.interface';
import { User } from '../models/user.interface';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})

export class UserService{
    private apiUrl = `${environment.apiUrl}/api/User`;

    constructor(private readonly http: HttpClient) {}

    getUserIds(){
        return this.http.get<{Id:string}[]>(`${this.apiUrl}?$select=id`);
    }

    updateUser(userId: string, username: string): Observable<any> {
        return this.http.put<any>(this.apiUrl, { userId, username });
    }
}