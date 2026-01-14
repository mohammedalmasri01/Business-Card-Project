import { Component } from '@angular/core';
import { CommonModule } from '@angular/common'; 
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms'; 
import { BusinessCardService } from '../../services/business-card.service';
import { BusinessCard } from '../../models/models';

@Component({
  selector: 'app-business-card-form',
  standalone: false,
  templateUrl: './business-card-form.component.html',
  styleUrls: ['./business-card-form.component.scss']
})
export class BusinessCardFormComponent {
  form: FormGroup;
  previewDataUrl: string | null = null;
  rawBase64: string | null = null;
  maxFileSizeBytes = 1 * 1024 * 1024; 
  allowedTypes = ['image/png', 'image/jpeg', 'image/jpg'];

  isSubmitting = false;
  errorMessage: string | null = null;
  successMessage: string | null = null;

  constructor(private fb: FormBuilder, private svc: BusinessCardService) {
    this.form = this.fb.group({
      fullName: ['', [Validators.required, Validators.maxLength(100)]],
      email: ['', [Validators.email]],
      phone: [''],
      address: [''],
      gender: [''],
      age: [null],
      profilePictureUrl: [null]
    });
  }

  onFileSelected(event: Event) {
    this.errorMessage = null;
    const input = event.target as HTMLInputElement;
    if (!input.files || input.files.length === 0) return;

    const file = input.files[0];

    if (!this.allowedTypes.includes(file.type)) {
      this.errorMessage = 'Only PNG and JPG images are allowed.';
      input.value = '';
      return;
    }

    if (file.size > this.maxFileSizeBytes) {
      this.errorMessage = 'File is too large. Max 1 MB allowed.';
      input.value = '';
      return;
    }

    const reader = new FileReader();
    reader.onload = () => {
      const dataUrl = reader.result as string;
      this.previewDataUrl = dataUrl;
      const commaIndex = dataUrl.indexOf(',');
      this.rawBase64 = commaIndex >= 0 ? dataUrl.substring(commaIndex + 1) : dataUrl;
      this.form.patchValue({ profilePictureUrl: this.rawBase64 });
    };
    reader.readAsDataURL(file);
  }

  removeImage() {
    this.previewDataUrl = null;
    this.rawBase64 = null;
    this.form.patchValue({ profilePictureUrl: null });
  }

  submit() {
    this.errorMessage = null;
    this.successMessage = null;

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const payload: BusinessCard = {
      fullName: this.form.value.fullName,
      email: this.form.value.email,
      phone: this.form.value.phone,
      address: this.form.value.address,
      gender: this.form.value.gender,
      age: this.form.value.age,
      profilePictureUrl: this.form.value.profilePictureUrl
    };

    this.isSubmitting = true;
    this.svc.create(payload).subscribe({
      next: () => {
        this.successMessage = 'Business card created successfully.';
        this.isSubmitting = false;
        this.form.reset();
        this.previewDataUrl = null;
        this.rawBase64 = null;
      },
      error: (err) => {
        console.error(err);
        this.errorMessage = err?.error?.message || 'Failed to create business card.';
        this.isSubmitting = false;
      }
    });
  }
}
