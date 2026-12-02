
import { Component, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Company } from '../../models/company.model';
import { CompanyService } from '../../services/company.service';

@Component({
  standalone: true,
  imports: [RouterLink],
  selector: 'app-company-list',
  templateUrl: './company-list.html',
  styleUrl: './company-list.css'
})
export class CompanyList implements OnInit {

  companies = signal<Company[]>([]);

  private baseUrl = 'https://localhost:7212';

  constructor(private companyService: CompanyService) {}

  ngOnInit() {
    this.loadCompanies();
  }

  // Load all companies
  loadCompanies() {
    this.companyService.getAll().subscribe({
      next: (response) => {
        this.companies.set(response);
      },
      error: (error) => {
        console.error('Error loading companies:', error);
      }
    });
  }

  // Count companies with logos
  get companiesWithLogo(): number {
    return this.companies().filter(company => !!company.logoUrl).length;
  }

  // Count companies with background images
  get companiesWithBackground(): number {
    return this.companies().filter(company => !!company.backgroundImageUrl).length;
  }

  // Get complete image URL
  getImageUrl(path: string | null): string | null {
    if (!path) {
      return null;
    }

    if (path.startsWith('http')) {
      return path;
    }

    return `${this.baseUrl}/${path.replace(/^\/+/, '')}`;
  }

  // Delete company
  deleteCompany(id: number) {
    if (confirm('Are you sure you want to delete this company?')) {

      this.companyService.delete(id).subscribe({
        next: () => {
          alert('Company deleted successfully!');
          this.loadCompanies();
        },
        error: (error) => {
          console.error('Error deleting company:', error);
          alert('Unable to delete company.');
        }
      });

    }
  }
}
