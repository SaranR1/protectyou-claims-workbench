
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ClaimsApiService } from '../../core/services/claims-api';
import { Claim } from '../../core/models/claim.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard implements OnInit {

  private readonly claimsApi = inject(ClaimsApiService);

  claims: Claim[] = [];

  isLoading = true;
  errorMessage = '';

  get totalClaims(): number {
    return this.claims.length;
  }

  get underReview(): number {
    return this.claims.filter(c => c.status === 'UnderReview').length;
  }

  get pendingDocuments(): number {
    return this.claims.filter(c => c.status === 'PendingDocuments').length;
  }

  get outstandingLiability(): number {
    return this.claims.reduce(
      (total, claim) => total + claim.outstandingLiability,
      0
    );
  }

  get recentClaims(): Claim[] {
    return [...this.claims]
      .sort(
        (a, b) =>
          new Date(b.reportedDate).getTime() -
          new Date(a.reportedDate).getTime()
      )
      .slice(0, 5);
  }

  ngOnInit(): void {
    this.loadClaims();
  }

  loadClaims(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.claimsApi.getClaims().subscribe({
      next: (data) => {
        this.claims = data;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Failed to load claims:', error);
        this.errorMessage =
          'Unable to load claims. Please check the API connection.';
        this.isLoading = false;
      }
    });
  }

  getStatusLabel(status: string): string {
    const labels: Record<string, string> = {
      Submitted: 'Submitted',
      UnderReview: 'Under Review',
      PendingDocuments: 'Pending Documents',
      AssessmentInProgress: 'Assessment',
      Approved: 'Approved',
      Rejected: 'Rejected',
      Settled: 'Settled',
      Closed: 'Closed'
    };

    return labels[status] ?? status;
  }
}
