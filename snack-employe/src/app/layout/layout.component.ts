import { Component } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { MatToolbarModule } from '@angular/material/toolbar';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [RouterLink, CommonModule, RouterOutlet,  MatIconModule, MatToolbarModule,],
  templateUrl: './layout.component.html',
  styleUrl: './layout.component.css'
})
export class LayoutComponent {
  isSidebarClosed = false;

  // Fonction pour inverser l'état de la sidebar
  toggleSidebar() {
    this.isSidebarClosed = !this.isSidebarClosed;
  }
}