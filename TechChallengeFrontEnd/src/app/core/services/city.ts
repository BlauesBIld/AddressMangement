import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CityOption } from '../../models/city-option';
import { CityPayload } from '../../models/city-payload';

@Injectable({
  providedIn: 'root'
})
export class CityService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'https://localhost:44357/api/cities';

  search(search?: string): Observable<CityOption[]> {
    let params = new HttpParams();

    const trimmed = search?.trim();
    if (trimmed) {
      params = params.set('search', trimmed);
    }

    return this.http.get<CityOption[]>(this.baseUrl, { params });
  }

  getAll(): Observable<CityOption[]> {
    return this.http.get<CityOption[]>(this.baseUrl);
  }

  create(payload: CityPayload): Observable<CityOption> {
    return this.http.post<CityOption>(this.baseUrl, payload);
  }

  update(id: number, payload: CityPayload): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
