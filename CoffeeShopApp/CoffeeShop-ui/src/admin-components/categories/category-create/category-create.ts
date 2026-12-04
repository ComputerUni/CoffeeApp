import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { CategoryService } from '../../../services/category-service';
import { Category } from '../../../models/category';
import { FormsModule } from '@angular/forms';
import { NotificationService } from '../../../services/notification-service';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-category-create',
  styleUrl: './category-create.css',
  templateUrl: './category-create.html',
})
export class CategoryCreate {
  private categoryService = inject(CategoryService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  //kategori tipinde model oluşturduk.
  category = {} as Category;

  create() {
    this.categoryService.create(this.category).subscribe({
      next: (res) => {
        this.notify.success(res || 'Kategori başarıyla oluşturuldu.');
        this.router.navigate(['/admin/categories']);
      },
      error: (err) => {
        console.log(err);
        this.notify.error('Kategori oluşturulurken bir hata oluştu.');
      },
    });
  }
}
