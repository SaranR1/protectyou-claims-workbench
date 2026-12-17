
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

  selectedFile: File | null = null;
  selectedDocumentType = '';
  isUploadingDocument = false;
  documentUploadError = '';
  documentUploadSuccess = '';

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

  documentTypes = [
  { label: 'Claim Form', value: 1 },
  { label: 'Identity Proof', value: 2 },
  { label: 'Policy Document', value: 3 },
  { label: 'Damage Photograph', value: 4 },
  { label: 'Repair Estimate', value: 5 },
  { label: 'Invoice', value: 6 },
  { label: 'Other', value: 7 }
];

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

  onFileSelected(event: Event): void {
  const input = event.target as HTMLInputElement;

  this.documentUploadError = '';
  this.documentUploadSuccess = '';

  if (!input.files?.length) {
    this.selectedFile = null;
    return;
  }

  const file = input.files[0];
  const allowedTypes = [
    'application/pdf',
    'image/jpeg',
    'image/png'
  ];

  if (!allowedTypes.includes(file.type)) {
    this.documentUploadError =
      'Only PDF, JPG and PNG files are allowed.';
    this.selectedFile = null;
    input.value = '';
    return;
  }

  if (file.size > 10 * 1024 * 1024) {
    this.documentUploadError =
      'File size cannot exceed 10 MB.';
    this.selectedFile = null;
    input.value = '';
    return;
  }

  this.selectedFile = file;
}

uploadDocument(): void {
  if (!this.claim || !this.selectedFile ||
      !this.selectedDocumentType) {
    this.documentUploadError =
      'Please select a file and document type.';
    return;
  }

  const adjusterId = this.claim.adjuster?.id;

  if (!adjusterId) {
    this.documentUploadError =
      'No adjuster is assigned to this claim.';
    return;
  }

  this.isUploadingDocument = true;
  this.documentUploadError = '';
  this.documentUploadSuccess = '';

  this.claimsApi.uploadClaimDocument(
    this.claim.id,
    this.selectedFile,
    Number(this.selectedDocumentType),
    adjusterId
  ).subscribe({
    next: () => {
      this.isUploadingDocument = false;
      this.documentUploadSuccess =
        'Document uploaded successfully.';

      this.selectedFile = null;
      this.selectedDocumentType = '';

      this.loadClaim(this.claim!.id);
    },
    error: (error) => {
      this.isUploadingDocument = false;
      this.documentUploadError =
        error.error?.message || 'Document upload failed.';
    }
  });
}

downloadDocument(documentId: string, fileName: string): void {
  if (!this.claim) return;

  this.claimsApi.downloadClaimDocument(
    this.claim.id,
    documentId
  ).subscribe({
    next: (blob) => {
      const url = window.URL.createObjectURL(blob);
      const link = document.createElement('a');

      link.href = url;
      link.download = fileName;
      link.click();

      window.URL.revokeObjectURL(url);
    },
    error: () => {
      this.errorMessage = 'Unable to download document.';
    }
  });
}

}
