import { JwtPayload } from './../../node_modules/jwt-decode/build/cjs/index.d';
import { HttpClient } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { UserLogin } from '../models/userLogin';
import { LoginResponse } from '../models/login-response';
import { jwtDecode } from 'jwt-decode';
import { Router } from '@angular/router';

@Service()
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  baseUrl = 'https://localhost:7250/api/users/';

  login(model: UserLogin) {
    return this.http.post<LoginResponse>(this.baseUrl + 'login', model);
  }

  decodeToken(token) {
    const decoded: JwtPayload = jwtDecode(token);
    return decoded;
  }

  isLoggedIn() {
    const token = localStorage.getItem('token');
    if (token) {
      return true;
    }
    return false;
  }

  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('userName');
    return this.router.navigate(['/login']);
  }
}
