import { ReservationStatus } from "../enums/reservation-status";

export interface Reservation {
  id: number,
  name: string,
  email: string,
  reservationDate: Date,
  reservationTime: string,
  personCount: number,
  reservationStatus: ReservationStatus
}
