import { Component, inject, OnInit } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { DashboardService } from '../../services/dashboard.service';
import { Dashboard } from '../../interfaces/dashboard';
import { CommonModule } from '@angular/common';
import { CommandeStats } from '../../interfaces/commande-stats';
import { MatCardModule } from '@angular/material/card';
import { EmployeService } from '../../services/employe.service';
import { Employe } from '../../interfaces/employe';
import { MatIconModule } from '@angular/material/icon';
import { StockService } from '../../services/stock.service';
import { Stock } from '../../interfaces/stock';

@Component({
  selector: 'app-dashbord',
  standalone: true,
  imports: [RouterLink, CommonModule, MatCardModule, MatIconModule],
  templateUrl: './dashbord.component.html',
  styleUrls: ['./dashbord.component.css']
})
export class DashbordComponent implements OnInit {
  authService = inject(AuthService);
  router = inject(Router);
  employeService = inject(EmployeService);
  stockService = inject(StockService);
  stats?: CommandeStats;  // stats est optionnel, il peut être 'undefined'
  filteredStats: any = {};
  employes: Employe[] = [];
  stockAlertes: Stock[] = [];

  constructor(private dashboardService: DashboardService, employeService: EmployeService, stockService: StockService) {}

  ngOnInit(): void {
    this.dashboardService.getStats().subscribe(data => {
      this.stats = data;
      if (this.stats) {
        // Si les stats sont définies, initialise filteredStats
        this.filteredStats = { commandes: this.stats.commandesAujourdhui, ca: this.stats.caAujourdhui };
      }
    });

    this.employeService.getAllEmployes().subscribe(data => {
      this.employes = data;
    });
    this.stockService.getAllStocks().subscribe(data => {
      this.stockAlertes = data.filter(s => s.quantiteDisponible < s.quantiteReservee);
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

 

  logout() {
    this.authService.logout();
    this.router.navigate(['/']);
  }
}
