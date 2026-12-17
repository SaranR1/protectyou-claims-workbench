
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { Claim } from '../models/claim.model';
import { environment } from '../../../environments/environment';

export interface UpdateClaimStatusRequest {
  newStatus: number;
  comments: string;
  adjusterId: string;
}

@Injectable({
  providedIn: 'root'
})
export class ClaimsApiService {

  private readonly http = inject(HttpClient);

  private readonly apiUrl = `${environment.apiUrl}/Claims`;

  getClaims(): Observable<Claim[]> {
    return this.http.get<Claim[]>(this.apiUrl);
  }

  getClaimById(id: string): Observable<Claim> {
    return this.http.get<Claim>(`${this.apiUrl}/${id}`);
  }

  updateClaimStatus(
    id: string,
    request: UpdateClaimStatusRequest
  ): Observable<void> {
    return this.http.patch<void>(
      `${this.apiUrl}/${id}/status`,
      request
    );
  }

  uploadClaimDocument(
  claimId: string,
  file: File,
  documentType: number,
  adjusterId: string
): Observable<any> {

  const formData = new FormData();

  formData.append('File', file);
  formData.append('DocumentType', documentType.toString());
  formData.append('AdjusterId', adjusterId);

  return this.http.post(
    `${this.apiUrl}/${claimId}/documents`,
    formData
  );
}

downloadClaimDocument(
  claimId: string,
  documentId: string
): Observable<Blob> {

  return this.http.get(
    `${this.apiUrl}/${claimId}/documents/${documentId}`,
    { responseType: 'blob' }
  );
}
}
