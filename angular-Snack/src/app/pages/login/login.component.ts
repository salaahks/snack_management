import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink, Router} from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { MatSnackBar } from '@angular/material/snack-bar'
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [RouterLink, ReactiveFormsModule, CommonModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})

export class LoginComponent implements OnInit {
  authService = inject(AuthService);
  matSnackBar = inject(MatSnackBar);
  router = inject(Router);
  hide = true;
  form!: FormGroup;
  fb = inject(FormBuilder);
  errorMessage: string = '';

  login() {
    this.authService.login(this.form.value).subscribe({
      next: (response) => {
        this.router.navigate(['layout/dashbord']);
      },
      error: (error) => {
        this.errorMessage = error.error?.message;
      },
    });
  }

  
ngOnInit(): void {
  this.form = this.fb.group({
    login:['', [Validators.required, Validators.email]],
    password:['', [Validators.required]],
    });
  }
}