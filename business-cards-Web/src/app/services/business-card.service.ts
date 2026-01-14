import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { BusinessCard } from '../models/models';

@Injectable({
  providedIn: 'root'
})
export class BusinessCardService {
  
  private baseUrl = 'https://localhost:7272/api/businesscard';

  constructor(private http: HttpClient) { }

  getAll(): Observable<BusinessCard[]> {
    return this.http.get<BusinessCard[]>(this.baseUrl);
  }

  getById(id: number): Observable<BusinessCard> {
    return this.http.get<BusinessCard>(`${this.baseUrl}/${id}`);
  }

  create(card: BusinessCard): Observable<BusinessCard> {
    const { id, ...cardWithoutId } = card; 
    return this.http.post<BusinessCard>(this.baseUrl, cardWithoutId);
  }

  update(id: number, card: BusinessCard): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}`, card);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`);
  }

  
  exportCsv(): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/export/csv`, { responseType: 'blob' });
  }

  exportXml(): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/export/xml`, { responseType: 'blob' });
  }
}
