import { Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { LoginRequest } from '../interfaces/login-request';
import { Observable, map } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { AuthResponse } from '../interfaces/auth-response';
import { jwtDecode } from 'jwt-decode';
import { UserDetail } from '../interfaces/user-detail';
import { ResetPasswordRequest } from '../interfaces/reset-password-request';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
 
  apiUrl: string = environment.apiUrl;
 private tokenKey = 'token';

  constructor(private http:HttpClient) { }

  login(data: LoginRequest): Observable<AuthResponse>{
    return this.http
    .post<AuthResponse>(`${this.apiUrl}Auth/login`,data)
    .pipe(
      map((response) => {
        if (response.isSuccess) {
          localStorage.setItem(this.tokenKey, response.token);
        }
        return response;
      })
    );
  }

forgetPassword = (email: string): Observable<AuthResponse> =>
  this.http.post<AuthResponse>(`${this.apiUrl}Auth/forgot-password`, {
    login: email 
  });

resetPassword = (data: ResetPasswordRequest): Observable<AuthResponse> =>
  this.http.post<AuthResponse>(`${this.apiUrl}Auth/reset-password`, data);

getDetail = (): Observable<UserDetail> =>
  this.http.get<UserDetail>(`${this.apiUrl}Auth/admin`, { withCredentials: true });


getUserDetail = () =>{
  const token = this.getToken();
  if (!token) return null;
  const decodedToken: any = jwtDecode(token);
  const userDetail = {
    id: decodedToken.nameid,
    prenom: decodedToken.prenom, 
    nom: decodedToken.nom, 
    email: decodedToken.email,
    telephone: decodedToken.telephone,
  };
  return userDetail;
}

isLoggedIn=():boolean=>{
  const token = this.getToken();
  if(!token) return false;
  return !this.isTokenExpired();
};

private isTokenExpired() {
 const token = this.getToken();
 if(!token) return true;
 const decoded = jwtDecode(token);
 const isTokenExpired = Date.now() > decoded['exp']! * 1000;
 if (isTokenExpired) this.logout();
 return isTokenExpired;
}

register(data: UserDetail): Observable<AuthResponse> {
  return this.http.post<AuthResponse>(`${this.apiUrl}Auth/Inscription`, data).pipe(
    map((response) => {
      if (response.isSuccess) {
        localStorage.setItem(this.tokenKey, response.token);
      }
      return response;
    })
  );
}

logout = (): void => { localStorage.removeItem(this.tokenKey);
};
getToken = (): string | null => localStorage.getItem(this.tokenKey);
}