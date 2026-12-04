import { Component, inject, OnInit } from '@angular/core';
import { CategoryService } from '../../../services/category-service';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { NotificationService } from '../../../services/notification-service';
import { Category } from '../../../models/category';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-category-update',
  styleUrl: './category-update.css',
  templateUrl: './category-update.html',
})
export class CategoryUpdate implements OnInit {
  //Update etmek için id değerini yakalamamız gerekiyor bu yüzden Input oluşturuyoruz.
  // @Input() id: Number;

  private categoryService = inject(CategoryService);
  private notify = inject(NotificationService);
  private router = inject(Router);
  // private cdr = inject(ChangeDetectorRef);

  category: Category = {} as Category;

  ngOnInit(): void {
    const rowData = history.state?.category as Category | undefined;
    if (!rowData) {
      this.router.navigate(['/admin/categories']);
      return;
    }

    this.category = { ...rowData };
  }

  //Sayfa yüklenir yüklenmez değeri sayfada basmak için
  // ngOnInit(): void {
  //   this.categoryService.getById(Number(this.id)).subscribe({
  //     next: (value) => {
  //       this.category = value;
  //       this.cdr.detectChanges();
  //     },
  //     error: (err) => {
  //       console.log(err);
  //     },
  //   });
  // }

  update(): void {
    this.categoryService.update(this.category).subscribe({
      next: (res) => {
        this.notify.success(res || 'Kategori başarıyla güncellendi.');
        this.router.navigate(['/admin/categories']);
      },
      error: (err) => {
        console.log(err);
        this.notify.error('Kategori güncellenirken bir hata oluştu');
      },
    });
  }
}
