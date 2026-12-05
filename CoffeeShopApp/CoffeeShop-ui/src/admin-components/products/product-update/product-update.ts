import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ProductService } from '../../../services/product-service';
import { NotificationService } from '../../../services/notification-service';
import { CategoryService } from '../../../services/category-service';
import { Product } from '../../../models/product';
import { Category } from '../../../models/category';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-product-update',
  styleUrl: './product-update.css',
  templateUrl: './product-update.html',
})
export class ProductUpdate implements OnInit {
  private productService = inject(ProductService);
  categoryService = inject(CategoryService);
  private notify = inject(NotificationService);
  private router = inject(Router);

  product: Product = {} as Product;
  categories = signal<Category[]>([]);

  ngOnInit(): void {
    const rowData = history.state?.product as Product | undefined;
    if (!rowData) {
      this.router.navigate(['/admin/categories']);
      return;
    }
    this.product = { ...rowData };
    this.categoryService.getAll().subscribe({
      next: (res) => {
        this.categories.set(res);
      },
      error: (err) => console.error('Kategori yükleme hatası:', err),
    });
  }

  update(): void {
    this.productService.update(this.product).subscribe({
      next: (res) => {
        this.notify.success(res || 'Ürün başarıyla güncellendi.');
        this.router.navigate(['/admin/products']);
      },
      error: (err) => {
        console.log(err);
        this.notify.error('Ürün güncellenirken bir hata oluştu');
      },
    });
  }
}
