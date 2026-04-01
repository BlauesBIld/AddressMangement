export interface AddressFilters {
  firstName?: string;
  lastName?: string;
  street?: string;
  city?: string;
  country?: string;
  sortBy?: string;
  sortDirection?: string;
  columns?: string[];
  page: number;
  pageSize: number;
}
