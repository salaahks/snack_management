import { Component, inject, OnInit } from '@angular/core';
import { ResetPasswordRequest } from '../../interfaces/reset-password-request';
import { FormsModule } from '@angular/forms';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AuthService } from '../../services/auth.service';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [FormsModule, MatSnackBarModule],
  templateUrl: './reset-password.component.html',
  styleUrl: './reset-password.component.css'
})
export class ResetPasswordComponent implements OnInit {
  resetPassword = {} as ResetPasswordRequest;
  authService = inject(AuthService);
  router = inject(Router);
  route = inject(ActivatedRoute);
  matSnack = inject(MatSnackBar);

  ngOnInit(): void {
    this.route.queryParams.subscribe((params) => {
      this.resetPassword.login = params["login"];
      this.resetPassword.token = params["token"];
    });
  }

  onSubmitResetPassword() {
    this.authService.resetPassword(this.resetPassword).subscribe({
      next: (res) => {
        this.matSnack.open('Mot de passe réinitialisé avec succès', 'Fermer', { duration: 3000 });
        this.router.navigate(['/']);
      },
      error: (err) => {
        console.error('Erreur lors de la réinitialisation du mot de passe :', err);
        this.matSnack.open('Erreur lors de la réinitialisation du mot de passe', 'Fermer', { duration: 3000 });
      }
    });
  }
}
