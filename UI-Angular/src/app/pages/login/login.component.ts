import { Component } from '@angular/core';
import { AuthService } from '../../services/auth.service';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule,
 MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule
  ],
  templateUrl: './login.component.html'
})
export class LoginComponent {
  email = '';
  password = '';
  error = '';
  constructor(private auth: AuthService, private router: Router) {}
  submit(){
    if(!this.email || !this.password){ this.error = 'Enter email and password'; return; }
    this.auth.login({email: this.email, password: this.password}).subscribe({
      next: res => {
        if(res.role === 'Admin') this.router.navigate(['/admin']);
        else this.router.navigate(['/customer']);
      },
      error: err => this.error = err.error?.message || 'Login failed'
    });
  }
}
