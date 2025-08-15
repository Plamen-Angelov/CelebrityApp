import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Celebrity } from '../Models/celebrity';
import { CelebrityUpdateRequest } from '../Models/celebrity-update-request';

@Injectable({
  providedIn: 'root'
})

export class CelebrityService {
  private readonly baseUrl = 'https://localhost:7275/api/celebrities';

  constructor(private httpClient: HttpClient) {}

  getCelebrities(): Observable<Celebrity[]> {
    return this.httpClient.get<Celebrity[]>(this.baseUrl);
  }

  getCelebrity(id: string): Observable<Celebrity> {
    return this.httpClient.get<Celebrity>(`${this.baseUrl}/${id}`);
  }

  updateCelebrity(id: string, celebrity: CelebrityUpdateRequest): Observable<Celebrity> {
    return this.httpClient.put<Celebrity>(`${this.baseUrl}/${id}`, celebrity);
  }

  deleteCelebrity(id: string): Observable<void> {
    return this.httpClient.delete<void>(`${this.baseUrl}/${id}`);
  }

  resetData(): Observable<void> {
    return this.httpClient.post<void>(`${this.baseUrl}/reset`, {});
  }
}
