import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { AddressList } from './address-list';
import { AddressService } from '../../../core/services/address';

describe('AddressList', () => {
  let component: AddressList;
  let fixture: ComponentFixture<AddressList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddressList],
      providers: [
        provideRouter([]),
        {
          provide: AddressService,
          useValue: {
            getPaged: () =>
              of({
                items: [],
                totalCount: 0,
                page: 1,
                pageSize: 10
              }),
            delete: () => of(void 0)
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AddressList);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
