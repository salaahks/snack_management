import { Component } from '@angular/core';
import { NavbarComponent } from '../navbar/navbar.component';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../services/auth.service';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatMenuModule } from '@angular/material/menu';
import { MatButtonModule } from '@angular/material/button';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { MatIconModule } from '@angular/material/icon';
import { StockService } from '../../services/stock.service';
import { MatBadgeModule } from '@angular/material/badge';

@Component({
  selector: 'app-layout',
  standalone: true,
  imports: [NavbarComponent, SidebarComponent, RouterOutlet, MatBadgeModule, CommonModule,MatToolbarModule,RouterLink,MatMenuModule,MatButtonModule,MatSnackBarModule,MatIconModule], 
  templateUrl: './layout.component.html',
  styleUrls: ['./layout.component.css']
})
export class LayoutComponent {
  isSidebarOpen = true;
  alertes: string[] = [];
  notificationCount = 0;
  showNotification = false;

  constructor(public authService: AuthService, private router: Router, private stockService: StockService) {
  }

  ngOnInit(): void {
    this.stockService.alertes$.subscribe(alertes => {
      this.alertes = alertes;
      this.showNotification = alertes.length > 0;
    });
  }

  toggleSidebar() {
    this.isSidebarOpen = !this.isSidebarOpen;
    console.log("Sidebar ouverte ?", this.isSidebarOpen);
  }
  
  logout() {
    this.authService.logout();
    this.router.navigate(['/']);
  }

  isLoggedIn() {
    return this.authService.isLoggedIn();
  }
 }
