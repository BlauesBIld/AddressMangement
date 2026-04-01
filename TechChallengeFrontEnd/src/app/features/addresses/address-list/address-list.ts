import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AddressService } from '../../../core/services/address';
import { AuthService } from '../../../core/services/auth';
import { AddressEntry } from '../../../models/address-entry';

@Component({
  selector: 'app-address-list',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './address-list.html',
  styleUrl: './address-list.css'
})
export class AddressList implements OnInit {
  protected readonly pageSizeOptions = [5, 10, 25, 50, 75, 100];
  protected readonly isColumnDropdownOpen = signal(false);
  protected readonly columnOptions = [
    { key: 'firstname', label: 'First name' },
    { key: 'lastname', label: 'Last name' },
    { key: 'street', label: 'Street' },
    { key: 'housenumber', label: 'House number' },
    { key: 'city', label: 'City' },
    { key: 'postalcode', label: 'Postal code' },
    { key: 'country', label: 'Country' }
  ] as const;
  protected readonly authService = inject(AuthService);
  private readonly addressService = inject(AddressService);
  private readonly formBuilder = inject(FormBuilder);

  protected readonly entries = signal<AddressEntry[]>([]);
  protected readonly isLoading = signal(false);
  protected readonly errorMessage = signal('');
  protected readonly totalCount = signal(0);
  protected readonly page = signal(1);
  protected readonly pageSize = signal(10);

  protected readonly filtersForm = this.formBuilder.nonNullable.group({
    firstName: [''],
    lastName: [''],
    street: [''],
    city: [''],
    country: [''],
    sortBy: ['lastName'],
    sortDirection: ['asc'],
    pageSize: [10],
    showFirstName: [true],
    showLastName: [true],
    showStreet: [true],
    showHouseNumber: [true],
    showCity: [true],
    showPostalCode: [true],
    showCountry: [false]
  });

  public ngOnInit(): void {
    this.loadEntries();
  }

  protected get totalPages(): number {
    return Math.max(1, Math.ceil(this.totalCount() / this.pageSize()));
  }

  protected applyFilters(): void {
    this.page.set(1);
    this.loadEntries();
  }

  protected resetFilters(): void {
    this.filtersForm.reset({
      firstName: '',
      lastName: '',
      street: '',
      city: '',
      country: '',
      sortBy: 'lastName',
      sortDirection: 'asc',
      pageSize: 10,
      showFirstName: true,
      showLastName: true,
      showStreet: true,
      showHouseNumber: true,
      showCity: true,
      showPostalCode: true,
      showCountry: false
    });
    this.page.set(1);
    this.loadEntries();
  }

  protected applyDisplayOptions(): void {
    this.page.set(1);
    this.loadEntries();
  }

  protected changePage(nextPage: number): void {
    if (nextPage < 1 || nextPage > this.totalPages || nextPage === this.page()) {
      return;
    }

    this.page.set(nextPage);
    this.loadEntries();
  }

  protected deleteEntry(entry: AddressEntry): void {
    const confirmed = window.confirm(`Delete ${entry.firstName ?? ''} ${entry.lastName ?? ''}?`);
    if (!confirmed) {
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.addressService
      .delete(entry.id)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: () => {
          const isLastItemOnPage = this.entries().length === 1 && this.page() > 1;
          if (isLastItemOnPage) {
            this.page.update((currentPage) => currentPage - 1);
          }
          this.loadEntries();
        },
        error: () => {
          this.errorMessage.set('Deleting the address entry failed. Please try again.');
        }
      });
  }

  private loadEntries(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    const filters = this.filtersForm.getRawValue();
    this.pageSize.set(Number(filters.pageSize));

    this.addressService
      .getPaged({
        ...filters,
        columns: this.selectedColumns(),
        page: this.page(),
        pageSize: Number(filters.pageSize)
      })
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (result) => {
          this.entries.set(result.items);
          this.totalCount.set(result.totalCount);
          this.page.set(result.page);
          this.pageSize.set(result.pageSize);
        },
        error: () => {
          this.entries.set([]);
          this.totalCount.set(0);
          this.errorMessage.set('Loading address entries failed. Check that the backend is running.');
        }
      });
  }

  protected toggleColumnDropdown(): void {
    this.isColumnDropdownOpen.update((open) => !open);
  }

  protected applyColumnSelection(): void {
    this.isColumnDropdownOpen.set(false);
    this.page.set(1);
    this.loadEntries();
  }

  protected selectedColumns(): string[] {
    const raw = this.filtersForm.getRawValue();
    return [
      raw.showFirstName ? 'firstName' : null,
      raw.showLastName ? 'lastName' : null,
      raw.showStreet ? 'street' : null,
      raw.showHouseNumber ? 'houseNumber' : null,
      raw.showCity ? 'city' : null,
      raw.showPostalCode ? 'postalCode' : null,
      raw.showCountry ? 'country' : null
    ].filter((value): value is string => value !== null);
  }

  protected isColumnVisible(column: string): boolean {
    return this.selectedColumns().some((selected) => selected.toLowerCase() === column.toLowerCase());
  }

  protected columnSummary(): string {
    const labels = this.columnOptions
      .filter((option) => this.isColumnVisible(option.key))
      .map((option) => option.label);

    return labels.length ? labels.join(', ') : 'No columns selected';
  }
}
