export interface AddressEntry {
  id: number;
  firstName: string | null;
  lastName: string | null;
  street: string | null;
  houseNumber: string | null;
  cityId: number;
  cityName: string | null;
  postalCode: string | null;
  countryId: number;
  countryName: string | null;
  countryIsoCode: string | null;
}
