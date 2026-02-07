import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface LoginEmployeDTO {
  login: string;
  password: string;
}

export interface EmployeInfo {
  idEmploye: number;
  nom: string;
  prenom: string;
  email: string;
  poste: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:9000/api/employe-auth';

  constructor(private http: HttpClient) {}

  // Connexion
  login(dto: LoginEmployeDTO): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, dto, { withCredentials: true });
  }

  // Récupérer l'utilisateur connecté
  getEmployeConnecte(): Observable<EmployeInfo> {
    return this.http.get<EmployeInfo>(`${this.apiUrl}/me`, { withCredentials: true });
  }

  // Déconnexion
  logout(): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/logout`, {}, { withCredentials: true });
  }
}
