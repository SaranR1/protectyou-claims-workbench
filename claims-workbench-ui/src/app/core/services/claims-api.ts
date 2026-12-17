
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
}
