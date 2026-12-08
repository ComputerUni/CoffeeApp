import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CategoryService } from '../../services/category-service';
import { toSignal } from '@angular/core/rxjs-interop';
import { ProductService } from '../../services/product-service';
import { Product } from '../../models/product';
import { PageHeader } from '../shared/page-header/page-header';

@Component({
  imports: [RouterLink, PageHeader],
  selector: 'app-menu',
  styleUrl: './menu.css',
  templateUrl: './menu.html',
})
export class Menu {
  private categoryService = inject(CategoryService);
  categories = toSignal(this.categoryService.getWithProducts());
}
