import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Employe } from '../../interfaces/employe';
import { EmployeService } from '../../services/employe.service';
import { LayoutComponent } from '../../layout/layout/layout.component';

@Component({
  selector: 'app-employe',
  standalone: true,
  imports: [CommonModule, FormsModule, LayoutComponent],
  templateUrl: './employe.component.html',
  styleUrls: ['./employe.component.css']
})

export class EmployeComponent implements OnInit {
  employes: Employe[] = [];
  employe: Employe = {
    idEmploye: 0,
    login: '',
    password: '',
    nom: '',
    prenom: '',
    genre: true,
    adresse: '',
    email: '',
    telephone: '',
    dateNaissance: new Date(),
    poste: '',
    salaire: 0,
    dateEmbauche: new Date(),
    image: ''
  };
  isEditMode = false;
  showForm = false; // Formulaire masqué par défaut
  isDetailsModalOpen = false;
  isFormModalOpen = false;
  selectedEmploye: Employe | null = null; // Stocke l'employé sélectionné

  constructor(private employeService: EmployeService) {}

  ngOnInit() {
    this.getAllEmployes();
  }

  getAllEmployes() {
    this.employeService.getAllEmployes().subscribe({
      next: (data) => this.employes = data,
      error: (err) => console.error(err)
    });
  }

  saveEmploye() {
    if (this.isEditMode) {
      this.employeService.updateEmploye(this.employe.idEmploye, this.employe).subscribe({
        next: () => {
          this.getAllEmployes();
          this.resetForm();
        },
        error: (err) => console.error(err)
      });
    } else {
      this.employeService.addEmploye(this.employe).subscribe({
        next: () => {
          this.getAllEmployes();
          this.resetForm();
        },
        error: (err) => console.error(err)
      });
    }
  }

  editEmploye(emp: Employe) {
    this.isEditMode = true;
    this.employe = { ...emp };
    this.showForm = true;
  }

  deleteEmploye(id: number) {
    this.employeService.deleteEmploye(id).subscribe({
      next: () => this.getAllEmployes(),
      error: (err) => console.error(err)
    });
  }

  resetForm() {
    this.isEditMode = false;
    this.showForm = false;
    this.employe = {
      idEmploye: 0,
      login: '',
      password: '',
      nom: '',
      prenom: '',
      genre: true,
      adresse: '',
      email: '',
      telephone: '',
      dateNaissance: new Date(),
      poste: '',
      salaire: 0,
      dateEmbauche: new Date(),
      image: ''
    };
  }

  toggleForm() {
    this.showForm = !this.showForm;
  }

  toggleDetails(emp: Employe) {
    this.selectedEmploye = emp;
    this.isDetailsModalOpen = true;
  }
  
  closeFormModal() {
    this.isFormModalOpen = false;
  }

  showDetailsModal(emp: Employe) {
    this.selectedEmploye = emp;
    this.isDetailsModalOpen = true;
  }

  closeDetailsModal() {
    this.isDetailsModalOpen = false;
    this.selectedEmploye = null;
  }
}
