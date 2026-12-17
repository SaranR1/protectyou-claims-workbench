
import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ClaimsApiService } from '../../core/services/claims-api';
import { Claim } from '../../core/models/claim.model';
import { DatePipe, DecimalPipe } from '@angular/common';

@Component({
  selector: 'app-claim-details',
  standalone: true,
  imports: [RouterLink, DatePipe, DecimalPipe],
  templateUrl: './claim-details.html',
  styleUrl: './claim-details.scss'
})
export class ClaimDetails implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly claimsApi = inject(ClaimsApiService);

  claim: Claim | null = null;
  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    const claimId = this.route.snapshot.paramMap.get('id');

    if (!claimId) {
      this.errorMessage = 'Invalid claim ID.';
      this.isLoading = false;
      return;
    }

    this.claimsApi.getClaimById(claimId).subscribe({
      next: (data) => {
        this.claim = data;
        this.isLoading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load claim details. Please try again.';
        this.isLoading = false;
      }
    });
  }
}
