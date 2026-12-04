import { inject, Injectable } from '@angular/core';
import { HotToastService } from '@ngxpert/hot-toast';
import Swal from 'sweetalert2';

@Injectable({
  providedIn: 'root',
})
export class NotificationService {
  private toast = inject(HotToastService);

success(message: string) {
    this.toast.success(message, {
      position: 'top-right',
      duration: 3000,
      autoClose: true,
      dismissible: true,
      className: 'koppee-toast-slide',
      style: {
        border: '1px solid #DA9F5B',
        padding: '12px 16px',
        color: '#241714',
        background: '#FFFDFB',
        fontWeight: '500',
      },
      iconTheme: {
        primary: '#DA9F5B',
        secondary: '#FFFFFF',
      },
    });
  }

  error(message: string) {
    this.toast.error(message, {
      position: 'top-right',
      duration: 3500,
      autoClose: true,
      dismissible: true,
      className: 'koppee-toast-slide',
    });
  }

  confirmDelete(title = 'Emin misiniz ?', text = 'Bu kayıt kalıcı olarak silinecektir!') {
    return Swal.fire({
      title,
      text,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#DA9F58',
      cancelButtonColor: '#33211D',
      confirmButtonText: 'Evet, Sil!',
      cancelButtonText: 'Vazgeç',
    });
  }
}
