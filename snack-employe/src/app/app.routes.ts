import { Routes } from '@angular/router';
import { LayoutComponent } from './layout/layout.component';
import { HomePageComponent } from './home-page/home-page.component';
import { CategorieProduitComponent } from './components/categorie-produit.component';
import { PanierComponent } from './panier/panier.component';
import { CommandeComponent } from './components/commande/commande.component';
import { PaiementComponent } from './components/paiement/paiement.component';
import { AuthComponent } from './components/auth/auth.component';
import { FactureComponent } from './components/facture/facture.component';

export const routes: Routes = [
  { path: '', component: AuthComponent },
  { 
    path: 'layout', component: LayoutComponent, 
    children: [
      { path: 'home', component: HomePageComponent },
      { path: 'categorie-produit', component: CategorieProduitComponent },
      { path: 'panier', component: PanierComponent },
      { path: 'commande', component: CommandeComponent },
      { path: 'paiement/:idCommande', component: PaiementComponent },
      { path: 'facture/:idCommande', component: FactureComponent },
    ]
  },
];
