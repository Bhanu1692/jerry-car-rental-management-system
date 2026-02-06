import { Component, OnInit } from '@angular/core';
import { CityService } from '../../services/city.service';
import { CarService } from '../../services/car.service';
import { BookingService } from '../../services/booking.service';
import { City } from '../../models/city.model';
import { Car } from '../../models/car.model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatTableModule } from '@angular/material/table';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, FormsModule,
   MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatTableModule
  ],
  templateUrl: './admin.component.html'
})
export class AdminComponent implements OnInit {
  // data
  cities: City[] = [];
  bookings: any[] = [];

  // form fields
  model = '';
  brand = '';
  pricePerDay: number | null = null;
  cityId: number | null = null;

  // filter
  filterCityId?: number;

  // Material table columns
  displayedColumns: string[] = ['carModel', 'dates', 'price', 'customer'];

  constructor(
    private citySrv: CityService,
    private carSrv: CarService,
    private bookingSrv: BookingService
  ) {}

  ngOnInit() {
    // load cities and bookings on init
    this.citySrv.getAll().subscribe(c => (this.cities = c));
    this.loadBookings();
  }

  addCar() {
    if (!this.model || !this.brand || !this.pricePerDay || !this.cityId) {
      alert('Fill all fields');
      return;
    }

    const car: Car = {
      id: 0, // backend will assign
      model: this.model,
      brand: this.brand,
      pricePerDay: this.pricePerDay,
      cityId: this.cityId,
      status: 'available'
    };

    this.carSrv.addCar(car).subscribe(() => {
      alert('Car added');
      this.model = '';
      this.brand = '';
      this.pricePerDay = null;
      this.cityId = null;
     
    });
  }

  updateStatus(carId: number, status: string) {
    const newStatus = status === 'available' ? 'unavailable' : 'available';
    this.carSrv.updateStatus(carId, newStatus).subscribe(() => {
      alert('Status updated');
    });
  }

  loadBookings() {
    this.bookingSrv
      .adminAll(this.filterCityId)
      .subscribe(b => (this.bookings = b));
  }
}
