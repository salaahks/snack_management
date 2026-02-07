import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../services/auth.service';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatIcon } from '@angular/material/icon';

@Component({
  selector: 'app-forget-password',
  standalone: true,
  imports: [FormsModule, MatSnackBarModule, MatIcon],
  templateUrl: './forget-password.component.html',
  styleUrl: './forget-password.component.css'
})
export class ForgetPasswordComponent {
  email: string='';
  authService = inject(AuthService);
  matSnackbar = inject(MatSnackBar);
  showEmailSent = false;
  isSubmitting = false;
  

  forgetPassword() {
    if (!this.email) {
      this.matSnackbar.open("Veuillez entrer votre adresse e-mail.", "Fermer", {
        duration: 5000,
      });
      return;
    }

    this.isSubmitting = true;

    this.authService.forgetPassword(this.email).subscribe({
      next: (response) => {
        if (response.isSuccess) {
          this.matSnackbar.open(response.message, "Fermer", {
            duration: 5000
          });
          this.showEmailSent = true;
        } else {
          this.matSnackbar.open(response.message, "Fermer", {
            duration: 5000
          });
        }
      },
      error: (err) => {
        this.matSnackbar.open("Erreur lors de la réinitialisation du mot de passe.", "Fermer", {
          duration: 5000,
        });
        console.error("Erreur:", err);
      },
      complete: () => {
        this.isSubmitting = false;
      }
    });
  }
}
