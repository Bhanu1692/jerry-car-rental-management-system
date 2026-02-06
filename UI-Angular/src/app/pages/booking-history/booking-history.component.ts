import { Component, OnInit } from '@angular/core';
import { BookingService } from '../../services/booking.service';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-booking-history',
  standalone: true,
 imports: [CommonModule], 
  templateUrl: './booking-history.component.html',
  styleUrl: './booking-history.component.scss'
})
export class BookingHistoryComponent implements OnInit {
  bookings: any[] = [];
  constructor(private bookingSrv: BookingService) {}
  ngOnInit(){ this.bookingSrv.history().subscribe(b => this.bookings = b); }
}