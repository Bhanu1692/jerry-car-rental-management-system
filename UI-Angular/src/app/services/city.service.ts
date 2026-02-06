import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { City } from '../models/city.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class CityService {
  private base = `${environment.apiBaseUrl}/cities`;
  constructor(private http: HttpClient) {}
  getAll() { return this.http.get<City[]>(this.base); }
}
