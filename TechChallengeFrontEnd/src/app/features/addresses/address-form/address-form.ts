import { Component, DestroyRef, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable, catchError, debounceTime, distinctUntilChanged, finalize, of, switchMap, tap } from 'rxjs';
import { AddressService } from '../../../core/services/address';
import { CityOption } from '../../../models/city-option';
import { CityService } from '../../../core/services/city';

@Component({
  selector: 'app-address-form',
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './address-form.html',
  styleUrl: './address-form.css'
})
export class AddressForm implements OnInit {
  private static readonly houseNumberPattern = /^(?=.*\d)[A-Za-z0-9\s/-]+$/;
  private readonly formBuilder = inject(FormBuilder);
  private readonly addressService = inject(AddressService);
  private readonly cityService = inject(CityService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);

  protected readonly isSaving = signal(false);
  protected readonly isLoading = signal(false);
  protected readonly isLoadingCities = signal(false);
  protected readonly isCityDropdownOpen = signal(false);
  protected readonly errorMessage = signal('');
  protected readonly citySearchError = signal('');
  protected readonly cityResults = signal<CityOption[]>([]);
  protected readonly submitLabel = computed(() => (this.isEditMode() ? 'Save changes' : 'Create entry'));

  private readonly entryId = signal<number | null>(null);
  protected readonly isEditMode = computed(() => this.entryId() !== null);
  protected readonly selectedCity = signal<CityOption | null>(null);
  protected readonly citySearchControl = new FormControl('', { nonNullable: true });

  protected readonly form = this.formBuilder.nonNullable.group({
    firstName: ['', [Validators.required, Validators.maxLength(100)]],
    lastName: ['', [Validators.required, Validators.maxLength(100)]],
    street: ['', [Validators.required, Validators.maxLength(200)]],
    houseNumber: ['', [Validators.required, Validators.maxLength(20), Validators.pattern(AddressForm.houseNumberPattern)]],
    cityId: [0, [Validators.required, Validators.min(1)]]
  });

  public ngOnInit(): void {
    this.citySearchControl.valueChanges
      .pipe(
        debounceTime(200),
        distinctUntilChanged(),
        tap(() => {
          this.isLoadingCities.set(true);
          this.citySearchError.set('');
        }),
        switchMap((search) =>
          this.cityService.search(search).pipe(
            catchError(() => {
              this.citySearchError.set('Loading cities failed. Please try again.');
              return of<CityOption[]>([]);
            }),
            finalize(() => this.isLoadingCities.set(false))
          )
        ),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((cities) => {
        this.cityResults.set(cities);
      });

    this.loadCities();

    const idParam = this.route.snapshot.paramMap.get('id');
    if (!idParam) {
      return;
    }

    const parsedId = Number(idParam);
    if (!Number.isInteger(parsedId) || parsedId <= 0) {
      this.errorMessage.set('The selected address entry could not be loaded.');
      return;
    }

    this.entryId.set(parsedId);
    this.loadEntry(parsedId);
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set('');

    const request = this.form.getRawValue();
    const operation: Observable<unknown> = this.isEditMode()
      ? this.addressService.update(this.entryId()!, request)
      : this.addressService.create(request);

    operation.pipe(finalize(() => this.isSaving.set(false))).subscribe({
      next: () => {
        void this.router.navigate(['/addresses']);
      },
      error: () => {
        this.errorMessage.set('Saving the address entry failed. Please review the form and try again.');
      }
    });
  }

  protected fieldError(fieldName: keyof typeof this.form.controls): string {
    const control = this.form.controls[fieldName];
    if (!control.touched || !control.errors) {
      return '';
    }

    if (control.errors['required']) {
      return 'This field is required.';
    }

    if (control.errors['maxlength']) {
      return `Maximum length is ${control.errors['maxlength'].requiredLength} characters.`;
    }

    if (control.errors['pattern']) {
      return "House number must contain at least one digit and may only include letters, numbers, spaces, '/' or '-'.";
    }

    if (control.errors['min']) {
      return 'Please select a city.';
    }

    return 'Invalid value.';
  }

  protected selectCity(city: CityOption): void {
    this.selectedCity.set(city);
    this.form.controls.cityId.setValue(city.id);
    this.citySearchControl.setValue(this.formatCityLabel(city), { emitEvent: false });
    this.cityResults.set([city]);
    this.citySearchError.set('');
    this.isCityDropdownOpen.set(false);
  }

  protected clearSelectedCity(): void {
    this.selectedCity.set(null);
    this.form.controls.cityId.setValue(0);
    this.citySearchControl.setValue('', { emitEvent: false });
    this.isCityDropdownOpen.set(false);
    this.loadCities();
  }

  protected cityTrackBy(index: number, city: CityOption): number {
    return city.id;
  }

  protected toggleCityDropdown(): void {
    if (this.isCityDropdownOpen()) {
      this.isCityDropdownOpen.set(false);
      return;
    }

    this.openCityDropdown();
  }

  protected openCityDropdown(): void {
    this.isCityDropdownOpen.set(true);
    this.citySearchControl.setValue('', { emitEvent: false });
    this.loadCities();
  }

  protected closeCityDropdown(): void {
    this.isCityDropdownOpen.set(false);
  }

  protected cityButtonLabel(): string {
    const city = this.selectedCity();
    return city ? this.formatCityLabel(city) : 'Select a city';
  }

  private loadEntry(id: number): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.addressService
      .getById(id)
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: (entry) => {
          const selectedCity: CityOption = {
            id: entry.cityId,
            name: entry.cityName ?? '',
            postalCode: entry.postalCode ?? '',
            countryId: entry.countryId,
            countryName: entry.countryName ?? '',
            countryIsoCode: entry.countryIsoCode ?? ''
          };

          this.form.setValue({
            firstName: entry.firstName ?? '',
            lastName: entry.lastName ?? '',
            street: entry.street ?? '',
            houseNumber: entry.houseNumber ?? '',
            cityId: entry.cityId
          });
          this.selectedCity.set(selectedCity);
          this.cityResults.set([selectedCity]);
          this.citySearchControl.setValue('', { emitEvent: false });
        },
        error: () => {
          this.errorMessage.set('The selected address entry could not be loaded.');
        }
      });
  }

  private loadCities(search = ''): void {
    this.isLoadingCities.set(true);
    this.citySearchError.set('');

    this.cityService
      .search(search)
      .pipe(
        catchError(() => {
          this.citySearchError.set('Loading cities failed. Please try again.');
          return of<CityOption[]>([]);
        }),
        finalize(() => this.isLoadingCities.set(false))
      )
      .subscribe((cities) => {
        this.cityResults.set(cities);
      });
  }

  private selectedCityLabel(): string {
    const city = this.selectedCity();
    return city ? this.formatCityLabel(city) : '';
  }

  private formatCityLabel(city: CityOption): string {
    return `${city.name} - ${city.postalCode} - ${city.countryName}`;
  }
}
