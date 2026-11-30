import { Injectable } from "@angular/core";
import { Company } from "../models/company.model";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
export type CompanyPayload = Omit<Company, "id">;

@Injectable({
    providedIn: 'root'
})

export class CompanyService {
    private apiUrl = 'https://localhost:7212/api/Company';

    constructor(private http: HttpClient) { }


    // Get Companies
    getAll(): Observable<Company[]> {
        return this.http.get<Company[]>(this.apiUrl);
    }

    // Get Company by ID
    getById(id: number): Observable<Company> {
        return this.http.get<Company>(`${this.apiUrl}/${id}`)
    }

    // Create Company
    create(company: CompanyPayload): Observable<Company> {
        return this.http.post<Company>(this.apiUrl, company);
    }
    //Update Company  
    update(id: number, company: CompanyPayload): Observable<Company> {
        return this.http.put<Company>(`${this.apiUrl}/${id}`, company);
    }

    //   Delete Company
    delete(id: number): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/${id}`);
    }

}