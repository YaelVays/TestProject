import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { JobCandidate, DashboardStats } from '../models/candidate.model';

@Injectable({ providedIn: 'root' })
export class CandidateService {
  private readonly apiUrl = 'http://localhost:5000/api/candidates'; // וודא פורט תקין

  constructor(private http: HttpClient) {}

  getDashboardStats(): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${this.apiUrl}/dashboard`);
  }

  getAllCandidates(): Observable<JobCandidate[]> {
    return this.http.get<JobCandidate[]>(this.apiUrl);
  }

  getRecommended(): Observable<JobCandidate[]> {
    return this.http.get<JobCandidate[]>(`${this.apiUrl}/recommended`);
  }

  addCandidate(candidate: Partial<JobCandidate>): Observable<JobCandidate> {
    return this.http.post<JobCandidate>(this.apiUrl, candidate);
  }

  updateCandidate(candidate: JobCandidate): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${candidate.id}`, candidate);
  }

  deleteCandidate(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  reviewAssignment(id: number, reviewData: any): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}/review`, reviewData);
  }
}