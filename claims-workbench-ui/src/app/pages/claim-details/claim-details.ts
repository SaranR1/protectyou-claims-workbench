
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { ClaimsApiService } from '../../core/services/claims-api';
import { Claim, ClaimEvent } from '../../core/models/claim.model';

type ClaimTab = 'overview' | 'activity' | 'documents';

@Component({
  selector: 'app-claim-details',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './claim-details.html',
  styleUrl: './claim-details.scss'
})
export class ClaimDetails implements OnInit {

  private readonly route = inject(ActivatedRoute);
  private readonly claimsApi = inject(ClaimsApiService);
  private readonly cdr = inject(ChangeDetectorRef);

  // =================================
  // COMPONENT STATE
  // =================================

  claim: Claim | null = null;

  activeTab: ClaimTab = 'overview';

  isLoading = true;
  isUpdatingStatus = false;
  isStatusDrawerOpen = false;

  errorMessage = '';
  successMessage = '';

  selectedStatus = '';
  statusComments = '';

  // =================================
  // STATUS ENUM MAPPING
  // =================================

  private readonly statusEnumValues: Record<string, number> = {
    Submitted: 1,
    UnderReview: 2,
    PendingDocuments: 3,
    AssessmentInProgress: 4,
    Approved: 5,
    Rejected: 6,
    Settled: 7,
    Closed: 8
  };

  // =================================
  // ALLOWED STATUS TRANSITIONS
  // =================================

  private readonly statusTransitions: Record<string, string[]> = {
    Submitted: [
      'UnderReview',
      'Rejected'
    ],

    UnderReview: [
      'PendingDocuments',
      'AssessmentInProgress',
      'Approved',
      'Rejected'
    ],

    PendingDocuments: [
      'UnderReview',
      'Rejected'
    ],

    AssessmentInProgress: [
      'PendingDocuments',
      'Approved',
      'Rejected'
    ],

    Approved: [
      'Settled'
    ],

    Rejected: [
      'Closed'
    ],

    Settled: [
      'Closed'
    ],

    Closed: []
  };

  // =================================
  // INITIALIZATION
  // =================================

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

  // =================================
  // TAB NAVIGATION
  // =================================

  setActiveTab(tab: ClaimTab): void {
    this.activeTab = tab;
    this.errorMessage = '';
    this.successMessage = '';
  }

  // =================================
  // LOAD CLAIM DETAILS
  // =================================

  loadClaim(id: string): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.claimsApi.getClaimById(id).subscribe({

      next: (data) => {
        this.claim = data;
        this.isLoading = false;
        this.selectedStatus = '';

        this.cdr.detectChanges();
      },

      error: (error) => {
        console.error('Claim details API error:', error);

        this.isLoading = false;
        this.errorMessage =
          'Unable to load claim details.';

        this.cdr.detectChanges();
      }

    });
  }

  // =================================
  // STATUS MANAGEMENT
  // =================================

  get availableStatuses(): string[] {
    if (!this.claim) {
      return [];
    }

    return this.statusTransitions[this.claim.status] ?? [];
  }

  getStatusLabel(status: string): string {

    const labels: Record<string, string> = {
      Submitted: 'Submitted',
      UnderReview: 'Under Review',
      PendingDocuments: 'Pending Documents',
      AssessmentInProgress: 'Assessment In Progress',
      Approved: 'Approved',
      Rejected: 'Rejected',
      Settled: 'Settled',
      Closed: 'Closed'
    };

    return labels[status] ?? status;
  }

  // =================================
  // OPEN STATUS DRAWER
  // =================================

  openStatusDrawer(): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.selectedStatus = '';
    this.statusComments = '';

    this.isStatusDrawerOpen = true;
  }

  // =================================
  // CLOSE STATUS DRAWER
  // =================================

  closeStatusDrawer(): void {

    if (this.isUpdatingStatus) {
      return;
    }

    this.isStatusDrawerOpen = false;
    this.errorMessage = '';
  }

  // =================================
  // UPDATE CLAIM STATUS
  // =================================

  updateStatus(): void {

    if (!this.claim || !this.selectedStatus) {
      return;
    }

    // Validate assigned adjuster
    if (!this.claim.adjuster?.id) {
      this.errorMessage =
        'An adjuster must be assigned before updating the status.';
      return;
    }

    // Validate permitted transition
    if (!this.availableStatuses.includes(this.selectedStatus)) {
      this.errorMessage =
        'This status transition is not permitted.';
      return;
    }

    // Convert string status to numeric enum
    const newStatusValue =
      this.statusEnumValues[this.selectedStatus];

    if (newStatusValue === undefined) {
      this.errorMessage =
        'Invalid claim status selected.';
      return;
    }

    const claimId = this.claim.id;
    const updatedStatus = this.selectedStatus;

    this.isUpdatingStatus = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.claimsApi.updateClaimStatus(claimId, {
      newStatus: newStatusValue,
      comments: this.statusComments.trim(),
      adjusterId: this.claim.adjuster.id
    }).subscribe({

      next: () => {

        this.successMessage =
          `Claim status updated to ${this.getStatusLabel(updatedStatus)}.`;

        this.statusComments = '';
        this.selectedStatus = '';

        this.isStatusDrawerOpen = false;
        this.isUpdatingStatus = false;

        // Reload claim to get the updated status and activity event
        this.loadClaim(claimId);

        this.cdr.detectChanges();
      },

      error: (error) => {

        console.error('Status update failed:', error);

        this.errorMessage =
          error.error?.detail ||
          error.error?.message ||
          error.error?.title ||
          'Unable to update claim status. Please try again.';

        this.isUpdatingStatus = false;

        this.cdr.detectChanges();
      }

    });
  }

  // =================================
  // CLAIM ACTIVITY
  // =================================

  getEventLabel(eventType: string): string {

    const labels: Record<string, string> = {
      ClaimCreated: 'Claim Created',
      StatusChanged: 'Status Changed',
      NoteAdded: 'Note Added',
      DocumentUploaded: 'Document Uploaded',
      AdjusterAssigned: 'Adjuster Assigned',
      RepairerAssigned: 'Repairer Assigned',
      PaymentRecorded: 'Payment Recorded'
    };

    return labels[eventType] ?? eventType;
  }

  // =================================
  // SORT CLAIM EVENTS
  // =================================

  get sortedEvents(): ClaimEvent[] {

    return [...(this.claim?.events ?? [])].sort(
      (a, b) =>
        new Date(b.createdAtUtc).getTime() -
        new Date(a.createdAtUtc).getTime()
    );

  }

}
