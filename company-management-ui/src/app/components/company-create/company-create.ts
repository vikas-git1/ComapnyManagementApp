
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CompanyService } from '../../services/company.service';
import { Router } from '@angular/router';

@Component({
  standalone: true,
  imports: [ReactiveFormsModule],
  selector: 'app-company-create',
  styleUrl: './company-create.css',
  templateUrl: './company-create.html',
})
export class CompanyCreate {

  companyForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private companyService: CompanyService,
    private router: Router
  ) {
    this.companyForm = this.fb.group({
      name: ['', Validators.required],
      mainAddress: ['', Validators.required],
      saleAddress: ['', Validators.required],
      pinCode: ['', Validators.required],
      contactNumber: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]]
    });
  }

  onSubmit(): void {

    if (this.companyForm.invalid) {
      this.companyForm.markAllAsTouched();
      return;
    }

    this.companyService.create(this.companyForm.value).subscribe({

      next: (response) => {
        console.log('Company created successfully', response);
        this.router.navigate(['/']);
      },

      error: (error) => {
        console.error('Error occurred while creating company', error);
      }

    });
  }
}
