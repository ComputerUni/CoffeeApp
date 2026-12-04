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
      duration: 2500,
    });
  }

  error(message = 'Bir hata oluştu') {
    this.toast.error(message, {
      position: 'top-right',
      duration: 3000,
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
