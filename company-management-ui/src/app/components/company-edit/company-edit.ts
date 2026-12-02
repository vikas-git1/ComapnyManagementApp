
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CompanyService } from '../../services/company.service';

@Component({
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  selector: 'app-company-edit',
  templateUrl: './company-edit.html',
  styleUrl: './company-edit.css'
})
export class CompanyEdit implements OnInit {

  companyForm: FormGroup;

  id!: number;

  logoFile: File | null = null;
  backgroundFile: File | null = null;

  logoPreview: string | null = null;
  backgroundPreview: string | null = null;

  constructor(
    private fb: FormBuilder,
    private companyService: CompanyService,
    private route: ActivatedRoute,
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

  // Load existing company details
  ngOnInit(): void {
    this.id = Number(this.route.snapshot.paramMap.get('id'));

    this.companyService.getById(this.id).subscribe({
      next: (company) => {
        this.companyForm.patchValue(company);

        this.logoPreview = this.companyService.getImageUrl(company.logoUrl);
        this.backgroundPreview = this.companyService.getImageUrl(company.backgroundImageUrl);
      },
      error: (error) => {
        console.error('Error loading company:', error);
        alert('Unable to load company.');
      }
    });
  }

  // Select new company logo
  onLogoSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];

    if (file) {
      this.logoFile = file;
      this.logoPreview = URL.createObjectURL(file);
    }
  }

  // Select new background image
  onBackgroundSelected(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];

    if (file) {
      this.backgroundFile = file;
      this.backgroundPreview = URL.createObjectURL(file);
    }
  }

  // Submit updated company details
  onSubmit(): void {

    if (this.companyForm.invalid) {
      this.companyForm.markAllAsTouched();
      return;
    }

    const formData = new FormData();

    Object.entries(this.companyForm.value).forEach(([key, value]) => {
      formData.append(key, String(value ?? ''));
    });

    // Upload logo only if a new one is selected
    if (this.logoFile) {
      formData.append('Logo', this.logoFile);
    }

    // Upload background only if a new one is selected
    if (this.backgroundFile) {
      formData.append('BackgroundImage', this.backgroundFile);
    }

    this.companyService.update(this.id, formData).subscribe({
      next: () => {
        alert('Company updated successfully!');
        this.router.navigate(['/companies']);
      },
      error: (error) => {
        console.error('Error updating company:', error);
        alert('Unable to update company.');
      }
    });
  }
}
