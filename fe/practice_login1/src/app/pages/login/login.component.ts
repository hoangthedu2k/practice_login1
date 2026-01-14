import { Component } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { Login_Req } from '../../share/models/login-req.model';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})

export class LoginComponent {

  constructor(private authService: AuthService) {}
  request:Login_Req={username: '', password: ''};
login() {
  // Login logic here
  this.authService.login(this.request).subscribe({
    next: (response: any) => {
      this.authService.saveToken(response.token);
    },
    error: (error) => {
      console.error('Login failed', error);
    }
  });
}

}
