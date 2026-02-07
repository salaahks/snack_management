import { Routes } from '@angular/router';
import { LoginComponent } from './pages/login/login.component';
import { InscriptionComponent } from './pages/inscription/inscription.component';
import { DashbordComponent } from './home/dashbord/dashbord.component';
import { AccountComponent } from './pages/account/account.component';
import { EmployeComponent } from './home/employe/employe.component';
import { CategorieComponent } from './home/categorie/categorie.component';
import { StockComponent } from './home/stock/stock.component';
import { FournisseurComponent } from './home/fournisseur/fournisseur.component';
import { LayoutComponent } from './layout/layout/layout.component';
import { ProduitComponent } from './home/produit/produit.component';
import { ResetPasswordComponent } from './pages/reset-password/reset-password.component';
import { ForgetPasswordComponent } from './pages/forget-password/forget-password.component';

export const routes: Routes = [
  { path: '', component: LoginComponent },
  { path: 'inscription', component: InscriptionComponent },
  { path: 'produits/:categorieId', component: ProduitComponent }, 
  { path: 'reset-password', component: ResetPasswordComponent }, 
  { path: 'forget-password', component: ForgetPasswordComponent }, 
  { path: 'account/:id', component: AccountComponent },

  { 
    path: 'layout', component: LayoutComponent, // Layout avec sidebar
    children: [
      { path: 'dashbord', component: DashbordComponent },
      { path: 'employe', component: EmployeComponent },
      { path: 'categorie', component: CategorieComponent },
      { path: 'stock', component: StockComponent },
      { path: 'dashbord/stock', component: StockComponent },
      { path: 'fournisseur', component: FournisseurComponent },
      { path: 'produit', component: ProduitComponent},
     
    ]
  },

];
