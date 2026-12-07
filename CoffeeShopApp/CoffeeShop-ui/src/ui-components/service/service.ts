import { Component, inject } from '@angular/core';
import { ServiceService } from '../../services/service-service';
import { toSignal } from '@angular/core/rxjs-interop';

@Component({
  imports: [],
  selector: 'app-service',
  styleUrl: './service.css',
  templateUrl: './service.html',
})
export class Service {
  private serviceService = inject(ServiceService);
  private services = toSignal(this.serviceService.getAll());
}
