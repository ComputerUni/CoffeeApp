import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CategoryService } from '../../../services/category-service';
import { Category } from '../../../models/category';
import { NotificationService } from '../../../services/notification-service';

@Component({
  imports: [RouterLink],
  selector: 'app-category-list',
  styleUrl: './category-list.css',
  templateUrl: './category-list.html',
})
export class CategoryList implements OnInit {
  private categoryService = inject(CategoryService);
  private notify = inject(NotificationService);

  categories = signal<Category[]>([]);

  ngOnInit(): void {
    this.getCategories();
  }

  getCategories() {
    this.categoryService.getAll().subscribe({
      next: (response) => this.categories.set(response),
      error: (err) => console.error(err),
    });
  }

  delete(id: number) {
    this.notify.confirmDelete().then((result) => {
      if (result.isConfirmed) {
        this.categoryService.delete(id).subscribe({
          next: () => {
            this.categories.update((list) => list.filter((item) => item.id !== id));
            this.notify.success('Kategori başarıyla silindi');
          },
          error: (err) => {
            console.error(err);
            this.notify.error('Silme işlemi sırasında bir hata oluştu');
          },
        });
      }
    });
  }
}
