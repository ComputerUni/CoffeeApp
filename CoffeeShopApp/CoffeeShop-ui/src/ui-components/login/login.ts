import { Component, inject } from '@angular/core';
import { AuthService } from '../../services/auth-service';
import { Router, RouterLink } from '@angular/router';
import { UserLogin } from '../../models/userLogin';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-login',
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  private authService = inject(AuthService);
  private router = inject(Router);

  userLogin = {} as UserLogin;
  errorMessage;

  login() {
    this.authService.login(this.userLogin).subscribe({
      next: (value) => {
        localStorage.setItem('token', value.token);
        const decoded = this.authService.decodeToken(value.token);
        localStorage.setItem("userName", decoded.userName);
        this.router.navigate(['/admin/categories']);
      },
      error: (err) => {
        console.log('Login hatası: ', err);
        this.errorMessage = 'Kullanıcı Adı / Email veya Şifre Hatalı';
      },
    });
  }
}
