import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LayoutComponent } from './layout/layout.component';
import { NavbarComponent } from './navbar/navbar.component';
import { SidebarComponent } from './sidebar/sidebar.component';
import { RouterModule } from '@angular/router';



@NgModule({
  declarations: [LayoutComponent, NavbarComponent, SidebarComponent],
  imports: [CommonModule, RouterModule],
  exports: [LayoutComponent]
})
export class LayoutModule { }
