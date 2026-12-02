
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Company } from '../models/company.model';
import { environment } from '../../environments/environment';

export type CompanyPayload = Omit<Company, 'id'>;

@Injectable({
  providedIn: 'root'
})
export class CompanyService {

  private apiUrl = `${environment.apiUrl}/Company`;

  constructor(private http: HttpClient) {}

  // Get all companies
  getAll(): Observable<Company[]> {
    return this.http.get<Company[]>(this.apiUrl);
  }

  // Get company by ID
  getById(id: number): Observable<Company> {
    return this.http.get<Company>(`${this.apiUrl}/${id}`);
  }

  // Create company
  create(company: FormData): Observable<Company> {
    return this.http.post<Company>(this.apiUrl, company);
  }

  // Update company
  update(id: number, company: FormData): Observable<Company> {
    return this.http.put<Company>(`${this.apiUrl}/${id}`, company);
  }

  // Delete company
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  // Get complete image URL
  getImageUrl(path: string | null): string | null {
    if (!path) {
      return null;
    }

    if (path.startsWith('http')) {
      return path;
    }

    return `${environment.apiBaseUrl}/${path.replace(/^\/+/, '')}`;
  }
}
