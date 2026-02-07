import { CommonModule } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { MatCardModule } from '@angular/material/card';
import { DashboardService } from '../services/dashboard.service';
import { CommandeStats } from '../interfaces/commande-stats';

@Component({
  selector: 'app-home-page',
  standalone: true,
  imports: [CommonModule, RouterLink,  MatCardModule, MatIconModule],
  templateUrl: './home-page.component.html',
  styleUrl: './home-page.component.css'
})
export class HomePageComponent implements OnInit{
  router = inject(Router);
  filteredStats: any = {};
  stats?: CommandeStats;

  constructor(private dashboardService: DashboardService  ) {}
  ngOnInit(): void {
    this.dashboardService.getStats().subscribe(data => {
      this.stats = data;
      if (this.stats) {
        // Si les stats sont définies, initialise filteredStats
        this.filteredStats = { commandes: this.stats.commandesAujourdhui, ca: this.stats.caAujourdhui };
      }
    });
}

filterData(type: string): void {
  if (!this.stats) {
    return;  // Si stats est undefined, arrête la fonction
  }

  if (type === 'commandesAujourdhui') {
    this.filteredStats = { commandes: this.stats.commandesAujourdhui, ca: this.stats.caAujourdhui };
  } else if (type === 'commandesSemaine') {
    this.filteredStats = { commandes: this.stats.commandesSemaine, ca: this.stats.caSemaine };
  } else if (type === 'commandesMois') {
    this.filteredStats = { commandes: this.stats.commandesMois, ca: this.stats.caMois };
  }
}
}