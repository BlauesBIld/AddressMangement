import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { AddressForm } from './address-form';
import { AddressService } from '../../../core/services/address';
import { CityService } from '../../../core/services/city';

describe('AddressForm', () => {
  let component: AddressForm;
  let fixture: ComponentFixture<AddressForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddressForm],
      providers: [
        provideRouter([]),
        {
          provide: AddressService,
          useValue: {
            create: () => of({}),
            update: () => of(void 0),
            getById: () =>
              of({
                id: 1,
                firstName: 'Max',
                lastName: 'Mustermann',
                street: 'Main Street',
                houseNumber: '1',
                cityId: 1,
                cityName: 'Vienna',
                postalCode: '1010',
                countryId: 1,
                countryName: 'Austria',
                countryIsoCode: 'AT'
              })
          }
        },
        {
          provide: CityService,
          useValue: {
            search: () => of([])
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AddressForm);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
