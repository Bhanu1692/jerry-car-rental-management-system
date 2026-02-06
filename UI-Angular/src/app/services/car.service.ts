import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Car } from '../models/car.model';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class CarService {
  private base = `${environment.apiBaseUrl}/cars`;
  constructor(private http: HttpClient) {}
  getByCity(cityId: number) { return this.http.get<Car[]>(`${this.base}?cityId=${cityId}`); }
  addCar(car: Car) { return this.http.post<Car>(this.base, car); }
  updateStatus(id: number, status: string) { return this.http.put(`${this.base}/${id}/status`, status); }
}
