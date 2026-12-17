
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ClaimsApiService } from '../../core/services/claims-api';
import { Claim } from '../../core/models/claim.model';

@Component({
  selector: 'app-claim-details',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './claim-details.html',
  styleUrl: './claim-details.scss'
})
export class ClaimDetails implements OnInit {

  private readonly route = inject(ActivatedRoute);
  private readonly claimsApi = inject(ClaimsApiService);
  private readonly cdr = inject(ChangeDetectorRef);

  claim: Claim | null = null;
  isLoading = true;
  errorMessage = '';

  ngOnInit(): void {
    const claimId = this.route.snapshot.paramMap.get('id');

    if (!claimId) {
      this.errorMessage = 'Invalid claim ID.';
      this.isLoading = false;
      this.cdr.detectChanges();
      return;
    }

    this.loadClaim(claimId);
  }

  loadClaim(id: string): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.claimsApi.getClaimById(id).subscribe({
      next: (data) => {
        console.log('Claim details API response:', data);

        this.claim = data;
        this.isLoading = false;

        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Claim details API error:', error);

        this.isLoading = false;
        this.errorMessage = 'Unable to load claim details. Please try again.';

        this.cdr.detectChanges();
      }
    });
  }
}
