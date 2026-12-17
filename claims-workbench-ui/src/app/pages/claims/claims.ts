
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ChangeDetectorRef } from '@angular/core';
import { ClaimsApiService } from '../../core/services/claims-api';
import { Claim } from '../../core/models/claim.model';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-claims',
  standalone: true,
  imports: [CommonModule, FormsModule,RouterLink],
  templateUrl: './claims.html',
  styleUrl: './claims.scss'
})
export class Claims implements OnInit {

  private readonly claimsApi = inject(ClaimsApiService);
  private readonly cdr = inject(ChangeDetectorRef);

  claims: Claim[] = [];
  searchTerm = '';
  selectedStatus = 'All';
  selectedType = 'All';

  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.loadClaims();
  }

loadClaims(): void {
  this.isLoading = true;
  this.errorMessage = '';

  this.claimsApi.getClaims().subscribe({
  next: (data) => {
    this.claims = [...data];
    this.isLoading = false;
    this.cdr.detectChanges();
  },
  error: (error) => {
    console.error('Claims API error:', error);
    this.isLoading = false;
    this.errorMessage = 'Unable to load claims.';
    this.cdr.detectChanges();
  }
});
}

  get filteredClaims(): Claim[] {
    const search = this.searchTerm.trim().toLowerCase();

    return this.claims.filter(claim => {
      const matchesSearch =
        !search ||
        claim.claimNumber.toLowerCase().includes(search) ||
        claim.claimant.fullName.toLowerCase().includes(search) ||
        claim.policy.policyNumber.toLowerCase().includes(search);

      const matchesStatus =
        this.selectedStatus === 'All' ||
        claim.status === this.selectedStatus;

      const matchesType =
        this.selectedType === 'All' ||
        claim.claimType === this.selectedType;

      return matchesSearch && matchesStatus && matchesType;
    });
  }

  getStatusLabel(status: string): string {
    return status.replace(/([a-z])([A-Z])/g, '$1 $2');
  }
}
