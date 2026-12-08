import { ReservationStatus } from "../enums/reservation-status";

export interface Reservations {
  id: number,
  name: string,
  email: string,
  message?: string,
  reservationDate: Date,
  reservationTime: string,
  personCount: number,
  reservationStatus: ReservationStatus
}
