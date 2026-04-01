import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable, finalize } from 'rxjs';
import { CityService } from '../../../core/services/city';
import { CountryService } from '../../../core/services/country';
import { CityOption } from '../../../models/city-option';
import { Country } from '../../../models/country';

@Component({
  selector: 'app-cities-page',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './cities-page.html',
  styleUrl: './cities-page.css'
})
export class CitiesPage implements OnInit {
  private readonly cityService = inject(CityService);
  private readonly countryService = inject(CountryService);
  private readonly formBuilder = inject(FormBuilder);

  protected readonly cities = signal<CityOption[]>([]);
  protected readonly countries = signal<Country[]>([]);
  protected readonly isLoading = signal(false);
  protected readonly errorMessage = signal('');
  protected readonly editingId = signal<number | null>(null);

  protected readonly form = this.formBuilder.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    postalCode: ['', [Validators.required, Validators.maxLength(20)]],
    countryId: [0, [Validators.required, Validators.min(1)]]
  });

  public ngOnInit(): void {
    this.loadCountries();
    this.loadCities();
  }

  protected edit(city: CityOption): void {
    this.editingId.set(city.id);
    this.form.setValue({ name: city.name, postalCode: city.postalCode, countryId: city.countryId });
  }

  protected cancelEdit(): void {
    this.editingId.set(null);
    this.form.reset({ name: '', postalCode: '', countryId: 0 });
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
      ? this.cityService.update(this.editingId()!, payload)
      : this.cityService.create(payload);

    request.pipe(finalize(() => this.isLoading.set(false))).subscribe({
      next: () => {
        this.cancelEdit();
        this.loadCities();
      },
      error: () => this.errorMessage.set('Saving the city failed.')
    });
  }

  protected delete(city: CityOption): void {
    if (!window.confirm(`Delete ${city.name}?`)) {
      return;
    }

    this.isLoading.set(true);
    this.cityService.delete(city.id).pipe(finalize(() => this.isLoading.set(false))).subscribe({
      next: () => this.loadCities(),
      error: () => this.errorMessage.set('Deleting the city failed.')
    });
  }

  private loadCities(): void {
    this.isLoading.set(true);
    this.cityService.getAll().pipe(finalize(() => this.isLoading.set(false))).subscribe({
      next: (cities) => this.cities.set(cities),
      error: () => this.errorMessage.set('Loading cities failed.')
    });
  }

  private loadCountries(): void {
    this.countryService.getAll().subscribe({
      next: (countries) => this.countries.set(countries),
      error: () => this.errorMessage.set('Loading countries failed.')
    });
  }
}
