import { ContactModel } from './contact-model';
import { Product } from './product';
import { Reservations } from './reservations';

export interface Dashboard {
  totalCategoryCount: number;
  totalProductCount: number;
  totalReservationCount: number;
  totalContactCount: number;
  totalSubscriberCount: number;
  totalTestimonialCount: number;
  averageProductPrice: number;
  mostExpensiveProductName: string;
  cheapestProductName: string;
  lastContacts: ContactModel[];
  lastProducts: Product[];
  lastReservations: Reservations[];
}
