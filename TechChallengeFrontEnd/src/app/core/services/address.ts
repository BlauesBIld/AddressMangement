import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AddressEntry } from '../../models/address-entry';
import { AddressEntryPayload } from '../../models/address-entry-payload';
import { AddressFilters } from '../../models/address-filters';
import { PagedResult } from '../../models/paged-result';

@Injectable({
  providedIn: 'root'
})
export class AddressService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'https://localhost:44357/api/address-entries';

  getPaged(filters: AddressFilters): Observable<PagedResult<AddressEntry>> {
    let params = new HttpParams()
      .set('page', filters.page)
      .set('pageSize', filters.pageSize);

    params = this.appendIfPresent(params, 'firstName', filters.firstName);
    params = this.appendIfPresent(params, 'lastName', filters.lastName);
    params = this.appendIfPresent(params, 'street', filters.street);
    params = this.appendIfPresent(params, 'city', filters.city);
    params = this.appendIfPresent(params, 'country', filters.country);
    params = this.appendIfPresent(params, 'sortBy', filters.sortBy);
    params = this.appendIfPresent(params, 'sortDirection', filters.sortDirection);
    for (const column of filters.columns ?? []) {
      params = params.append('columns', column);
    }

    return this.http.get<PagedResult<AddressEntry>>(this.baseUrl, { params });
  }

  getById(id: number): Observable<AddressEntry> {
    return this.http.get<AddressEntry>(`${this.baseUrl}/${id}`);
  }

  create(payload: AddressEntryPayload): Observable<AddressEntry> {
    return this.http.post<AddressEntry>(this.baseUrl, payload);
  }

  update(id: number, payload: AddressEntryPayload): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  private appendIfPresent(params: HttpParams, key: string, value?: string): HttpParams {
    const trimmed = value?.trim();
    return trimmed ? params.set(key, trimmed) : params;
  }
}
