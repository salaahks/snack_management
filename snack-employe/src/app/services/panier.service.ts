import { Injectable } from '@angular/core';
import { Produit } from '../interfaces/produit';


@Injectable({
  providedIn: 'root'
})
export class PanierService {
  private cart: { produit: Produit, quantite: number }[] = [];

  constructor() {
    const storedCart = localStorage.getItem('cart');
    this.cart = storedCart ? JSON.parse(storedCart) : [];
  }

  getCart() {
    return this.cart;
  }

  private saveCart() {
    localStorage.setItem('cart', JSON.stringify(this.cart));
  }

  ajouterProduit(produit: Produit, quantite: number = 1) {
    const existingItem = this.cart.find(item => item.produit.idProduit === produit.idProduit);
    if (existingItem) {
      existingItem.quantite += quantite;
    } else {
      this.cart.push({ produit, quantite });
    }
    this.saveCart();
  }

  modifierQuantite(produitId: number, quantite: number) {
    const item = this.cart.find(item => item.produit.idProduit === produitId);
    if (item) {
      item.quantite = quantite;
      this.saveCart();
    }
  }

  clearCart() {
    this.cart = [];
    localStorage.removeItem('cart');
  }
}
