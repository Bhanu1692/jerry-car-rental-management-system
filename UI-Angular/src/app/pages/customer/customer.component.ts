import { Component, OnInit } from '@angular/core';
import { CityService } from '../../services/city.service';
import { CarService } from '../../services/car.service';
import { BookingService } from '../../services/booking.service';
import { City } from '../../models/city.model';
import { Car } from '../../models/car.model';
import { CreateBooking } from '../../models/booking.model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatButtonModule } from '@angular/material/button';
import { MatRadioModule } from '@angular/material/radio';
import { MatListModule } from '@angular/material/list';
import { MatTable, MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-customer',
  standalone: true,
  imports: [CommonModule, FormsModule,
    MatFormFieldModule,
    MatSelectModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule,
    MatButtonModule,
    MatRadioModule,
    MatListModule,
    MatCardModule,
    MatTableModule

  ],
  templateUrl: './customer.component.html'
})
export class CustomerComponent implements OnInit {
  cities: City[] = [];
  selectedCityId?: number;
  cars: Car[] = [];
  startDate = '';
  endDate = '';
  selectedCarId?: number;
  bookings: any[] = [];
  filterCityId?: number;

  displayedColumns: string[] = ['carModel', 'dates', 'price', 'customer'];

  constructor(
    private citySrv: CityService,
    private carSrv: CarService,
    private bookingSrv: BookingService
  ) {}

  ngOnInit() {
    this.citySrv.getAll().subscribe(c => this.cities = c);
    console.log(this.cities);
    this.loadBookings();
  }

  selectCity() {
    if (this.selectedCityId) this.carSrv.getByCity(this.selectedCityId).subscribe(c => this.cars = c);
  }

  book() {
    if (!this.selectedCarId || !this.startDate || !this.endDate) {
      alert('Fill all fields');
      return;
    }
    const dto: CreateBooking = { carId: this.selectedCarId, startDate: this.startDate, endDate: this.endDate };
    this.bookingSrv.create(dto).subscribe({
      next: b => { 
        alert('Booked. Total: ' + b.totalPrice); 
        this.loadBookings(); 
      },
      error: err => alert(err.error?.message || 'Booking failed')
    });
  }

  loadBookings() {
    this.bookingSrv.history().subscribe(r => this.bookings = r);
  }
}

