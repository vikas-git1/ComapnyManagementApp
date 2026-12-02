
import { Component } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CompanyService } from '../../services/company.service';

@Component({
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  selector: 'app-company-create',
  templateUrl: './company-create.html',
  styleUrl: './company-create.css'
})
export class CompanyCreate {

  companyForm: FormGroup;

  logoFile: File | null = null;
  backgroundFile: File | null = null;

  logoPreview: string | null = null;
  backgroundPreview: string | null = null;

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

  // Select company logo
  onLogoSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];

    if (file) {
      this.logoFile = file;
      this.logoPreview = URL.createObjectURL(file);
    }
  }

  // Select company background image
  onBackgroundSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];

    if (file) {
      this.backgroundFile = file;
      this.backgroundPreview = URL.createObjectURL(file);
    }
  }

  // Submit company form
  onSubmit(): void {

    if (this.companyForm.invalid) {
      this.companyForm.markAllAsTouched();
      return;
    }

    const formData = new FormData();

    Object.entries(this.companyForm.value).forEach(([key, value]) => {
      formData.append(key, String(value ?? ''));
    });

    if (this.logoFile) {
      formData.append('Logo', this.logoFile);
    }

    if (this.backgroundFile) {
      formData.append('BackgroundImage', this.backgroundFile);
    }

    this.companyService.create(formData).subscribe({
      next: () => {
        alert('Company created successfully!');
        this.router.navigate(['/companies']);
      },
      error: (error) => {
        console.error('Error creating company:', error);
        alert('Unable to create company.');
      }
    });
  }
}
