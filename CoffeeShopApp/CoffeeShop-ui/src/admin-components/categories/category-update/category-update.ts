import { Component, inject } from '@angular/core';
import { CategoryService } from '../../../services/category-service';
import { Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule, RouterLink],
  selector: 'app-category-update',
  styleUrl: './category-update.css',
  templateUrl: './category-update.html',
})
export class CategoryUpdate {
  //Update etmek için id değerini yakalamamız gerekiyor bu yüzden Input oluşturuyoruz.
  // @Input() id: Number;

  private categoryService = inject(CategoryService);
  private router = inject(Router);
  // private cdr = inject(ChangeDetectorRef);

  category = history.state?.category;

  // category = {} as Category;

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
      next: () => {
        this.router.navigate(['/admin/categories']);
      },
      error: (err) => {
        console.log(err);
      },
    });
  }
}
