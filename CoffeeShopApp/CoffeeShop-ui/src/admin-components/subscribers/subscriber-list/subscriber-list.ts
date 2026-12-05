import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SubscriberService } from '../../../services/subscriber-service';
import { NotificationService } from '../../../services/notification-service';
import { Subscriber } from '../../../models/subscriber';
import { DatePipe } from '@angular/common';

@Component({
  imports: [RouterLink, DatePipe],
  selector: 'app-subscriber-list',
  styleUrl: './subscriber-list.css',
  templateUrl: './subscriber-list.html',
})
export class SubscriberList implements OnInit {
  private subscriberService = inject(SubscriberService);
  private notify = inject(NotificationService);
  subscribers = signal<Subscriber[]>([]);

  ngOnInit(): void {
    this.getSubscribers();
  }

  getSubscribers() {
    this.subscriberService.getAll().subscribe({
      next: (res) => this.subscribers.set(res),
      error: (err) => console.log(err),
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.subscriberService.delete(id).subscribe({
          next: () => {
            this.subscribers.update((list) => list.filter((item) => item.id !== id));
            this.notify.success('Abonelik bilgisi başarıyla silindi.');
          },
          error: (err) => {
            console.error(err);
            this.notify.error('Silme işlemi sırasında bir hata oluştu.');
          },
        });
      }
    });
  }
}
