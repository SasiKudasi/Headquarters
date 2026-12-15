import { Component, inject, OnInit, signal } from '@angular/core';
import { CategoriesService } from '../../services/categories-service';
import { ReactiveFormsModule, FormControl, FormGroup } from '@angular/forms';
import { CategoryResponse } from '../../models/category-response';
@Component({
  selector: 'app-categories',
  imports: [ReactiveFormsModule],
  templateUrl: './categories.html',
  styleUrl: './categories.css',
})
export class Categories implements OnInit {
  private readonly categoriesService = inject(CategoriesService);
  readonly createCategoryForm = new FormGroup({
    name: new FormControl('', { nonNullable: true })
  });
  protected readonly categories = signal<CategoryResponse[]>([]);
  ngOnInit(): void {
    this.categoriesService.getCategories().subscribe((categories) => {
      this.categories.set(categories);
    });
  }

  protected createCategory(): void {
    const name = this.createCategoryForm.controls.name.value || '';
    this.categoriesService.createCategory(name).subscribe((response) => {
      const newCategory: CategoryResponse = {
        id: response.id,
        name: name
      };
      this.categories.update((categories) => [...categories, newCategory]);
      this.createCategoryForm.reset();
    });
  }
}
