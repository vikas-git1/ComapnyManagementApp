import { Component, OnInit, signal } from '@angular/core';
import { Company } from '../../models/company.model';
import { CompanyService } from '../../services/company.service';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-company-list',
  styleUrl: './company-list.css',
  templateUrl: './company-list.html',
})
export class CompanyList implements OnInit {
  companies = signal<Company[]>([]);

  constructor(private companyService: CompanyService) { }

  ngOnInit(): void {
    this.loadCompanies();
  }

  loadCompanies(): void {
    this.companyService.getAll().subscribe({
      next: (response) => {
        this.companies.set(response);
        console.log(this.companies());
      },
      error: (error) => {
        console.error('Error fetching companies:', error);
      }
    })
  }

  deleteCompany(id: number): void{
    this.companyService.delete(id).subscribe({
      next:()=>{
      alert("Company Deleted successfully.");
      this.loadCompanies();
      },
      error:(error)=>{
        alert("Failed to delete the company.")
        console.log("Error occured while deleting the company", error);  
      }
    })
  }
}
