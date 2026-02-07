import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { CategorieProduitComponent } from './components/categorie-produit.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet,CategorieProduitComponent, CommonModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'snack-employe';
}
