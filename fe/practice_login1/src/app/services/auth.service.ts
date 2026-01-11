import { HttpClient } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { jwtDecode } from 'jwt-decode';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  currentUser = signal<any>(null);
  constructor(
    private http: HttpClient,
  private route: Router
  ) { 
   if (this.getToken()) {
      
    }

  }
  private apiUrl = 'http://localhost:3000/api/Auth';

  login(credentials: { username: string; password: string }) {
    return this.http.post(`${this.apiUrl}/login`, credentials);
  }
  saveToken(token: string) {
    localStorage.setItem('token', token);
    this.getCurrentUser();
    this.route.navigate(['/']);
  }
  getToken(): string | null {
    return localStorage.getItem('token');
  }
  logout() {
    localStorage.removeItem('token');
    this.currentUser.set(null);
    this.route.navigate(['/login']);
  } 
  getCurrentUser() {
    
    const decodedToken = jwtDecode(this.getToken()!);
    this.currentUser.set(decodedToken);
  }

  
}
