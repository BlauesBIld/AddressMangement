import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable, finalize } from 'rxjs';
import { CountryService } from '../../../core/services/country';
import { Country } from '../../../models/country';

@Component({
  selector: 'app-countries-page',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './countries-page.html',
  styleUrl: './countries-page.css'
})
export class CountriesPage implements OnInit {
  private readonly countryService = inject(CountryService);
  private readonly formBuilder = inject(FormBuilder);

  protected readonly countries = signal<Country[]>([]);
  protected readonly isLoading = signal(false);
  protected readonly errorMessage = signal('');
  protected readonly editingId = signal<number | null>(null);

  protected readonly form = this.formBuilder.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    isoCode: ['', [Validators.required, Validators.maxLength(10)]]
  });

  public ngOnInit(): void {
    this.loadCountries();
  }

  protected edit(country: Country): void {
    this.editingId.set(country.id);
    this.form.setValue({ name: country.name, isoCode: country.isoCode });
  }

  protected cancelEdit(): void {
    this.editingId.set(null);
    this.form.reset({ name: '', isoCode: '' });
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    this.errorMessage.set('');

    const payload = this.form.getRawValue();
    const request: Observable<unknown> = this.editingId()
      ? this.countryService.update(this.editingId()!, payload)
      : this.countryService.create(payload);

    request.pipe(finalize(() => this.isLoading.set(false))).subscribe({
      next: () => {
        this.cancelEdit();
        this.loadCountries();
      },
      error: () => this.errorMessage.set('Saving the country failed.')
    });
  }

  protected delete(country: Country): void {
    if (!window.confirm(`Delete ${country.name}?`)) {
      return;
    }

    this.isLoading.set(true);
    this.countryService.delete(country.id).pipe(finalize(() => this.isLoading.set(false))).subscribe({
      next: () => this.loadCountries(),
      error: () => this.errorMessage.set('Deleting the country failed.')
    });
  }

  private loadCountries(): void {
    this.isLoading.set(true);
    this.countryService.getAll().pipe(finalize(() => this.isLoading.set(false))).subscribe({
      next: (countries) => this.countries.set(countries),
      error: () => this.errorMessage.set('Loading countries failed.')
    });
  }
}
