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

  handleApiError(err: any, fallbackMessage = 'İşlem sırasında bir hata oluştu.') {
    let errorBody = err?.error;
    if (typeof errorBody === 'string') {
      try {
        errorBody = JSON.parse(errorBody);
      } catch {
        if (errorBody.trim().length > 0) {
          this.error(errorBody);
          return;
        }
      }
    }
    const validationErrors = errorBody?.errors;
    if (validationErrors && typeof validationErrors === 'object') {
      const messages = Object.values(validationErrors).flat() as string[];

      if (messages.length === 1) {
        this.error(messages[0]);
      } else if (messages.length > 1) {
        const listHtml = messages
          .map((msg) => `<li style="margin-bottom: 6px; text-align: left;">• ${msg}</li>`)
          .join('');
        Swal.fire({
          title: 'Lütfen Bilgileri Kontrol Edin',
          html: `<ul style="list-style: none; padding: 0; margin: 10px 0 0 0; color: #33211D; font-size: 14px;">${listHtml}</ul>`,
          icon: 'warning',
          confirmButtonColor: '#DA9F5B',
          confirmButtonText: 'Tamam',
        });
      }
      return;
    }

    if (typeof errorBody === 'string' && err.error.trim().length > 0) {
      this.error(err.error);
      return;
    }

    if (errorBody?.message) {
      this.error(err.error.message);
      return;
    }

    if (err?.status === 401 || err?.status === 403) {
      this.error('Bu işlem için yetkiniz bulunmuyor veya oturumunuz sona erdi.');
      return;
    }

    this.error(fallbackMessage);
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
