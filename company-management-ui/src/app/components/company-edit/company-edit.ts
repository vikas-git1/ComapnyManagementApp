import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CompanyService } from '../../services/company.service';

@Component({
  imports: [ReactiveFormsModule, RouterLink],
  selector: 'app-company-edit',
  styleUrl: './company-edit.css',
  templateUrl: './company-edit.html',
})
export class CompanyEdit implements OnInit {

  companyForm: FormGroup;
  companyId!: number;

  constructor(
    private fb: FormBuilder,
    private companyService: CompanyService,
    private router: Router,
    private route: ActivatedRoute
  ) {
    this.companyForm = this.fb.group({
      name: ["", Validators.required],
      mainAddress: ["", Validators.required],
      saleAddress: ["", Validators.required],
      pinCode: ["", Validators.required],
      contactNumber: ["", Validators.required],
      email: ["", [Validators.required, Validators.email]]
    })
  }

  ngOnInit(): void {
    this.companyId = Number(this.route.snapshot.paramMap.get('id'));

    this.companyService.getById(this.companyId).subscribe({
      next: (response) => {
        this.companyForm.patchValue(response);
      },
      error: (error) => {
      console.log("Error ocuured while updating the company", error);
      }
    });
  }

  onSubmit(): void {
    if (this.companyForm.invalid) {
      this.companyForm.markAllAsTouched();
      return;
    }

    this.companyService.update(this.companyId, this.companyForm.value).subscribe({
      next: (response) => {
        console.log("Company updated successfully", response);
        this.router.navigate(['/']);

      },
      error: (error) => {
        console.log("Error occured while updating the company", error);

      }
    })
  }
}
