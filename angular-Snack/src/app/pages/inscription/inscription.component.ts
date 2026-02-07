import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { UserDetail } from '../../interfaces/user-detail';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-inscription',
  standalone: true,
  imports: [RouterLink, CommonModule, FormsModule],
  templateUrl: './inscription.component.html',
  styleUrl: './inscription.component.css'
})
export class InscriptionComponent {
  utilisateur: UserDetail = {
    nom: '',
    prenom: '',
    login: '',
    password: '',
    confirmPassword:'',
    telephone:'',
  };

  message: string = '';
  constructor(private authService: AuthService, private router: Router) {}
  inscrire() {
    if (!this.utilisateur.nom || !this.utilisateur.prenom || !this.utilisateur.login || !this.utilisateur.password || !this.utilisateur.telephone || !this.utilisateur.confirmPassword) {
      alert('Veuillez remplir tous les champs');
      return;
    }

    if (this.utilisateur.password !== this.utilisateur.confirmPassword) {
      alert('Les mots de passe ne correspondent pas');
      return;
    }
    

    this.authService.register(this.utilisateur).subscribe({
      next: (response) => {
        alert('Inscription réussie !');
        this.router.navigate(['/']); // Redirige vers la connexion
      },
      error: (err) => {
        console.error('Erreur lors de l\'inscription', err);
        alert('Échec de l\'inscription. Vérifiez les informations.');
      }
    });
  }
}