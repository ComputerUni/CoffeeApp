import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ProductService } from '../../../services/product-service';
import { CategoryService } from '../../../services/category-service';
import { NotificationService } from '../../../services/notification-service';
import { Product } from '../../../models/product';
import { Category } from '../../../models/category';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-product-create',
  styleUrl: './product-create.css',
  templateUrl: './product-create.html',
})
export class ProductCreate implements OnInit {
  private productService = inject(ProductService);
  categoryService = inject(CategoryService);
  private notify = inject(NotificationService);
  private router = inject(Router);

   product = {} as Product;
   categories = signal<Category[]>([]);

  ngOnInit(): void {
  this.categoryService.getAll().subscribe({
    next: (res) => {
      this.categories.set(res);
    },
    error: (err) => console.error('Kategori yükleme hatası:', err),
  });
}
  create() {
    this.productService.create(this.product).subscribe({
      next: (res) => {
        this.notify.success(res || 'Ürün başarıyla oluşturuldu.');
        this.router.navigate(['/admin/products']);
      },
      error: (err) => {
        console.error(err);
        this.notify.error('Ürün oluşturulurken bir hata oluştu.');
      },
    });
  }
}
