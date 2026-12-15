import { Component, inject, OnInit, signal } from '@angular/core';
import { CategoriesService } from '../../services/categories-service';
import { ReactiveFormsModule } from '@angular/forms';
import { CategoryResponse } from '../../models/category-response';
import { CreateCategoryForm } from '../../components/create-category-form/create-category-form';
@Component({
  selector: 'app-categories',
  imports: [ReactiveFormsModule, CreateCategoryForm],
  templateUrl: './categories.html',
  styleUrl: './categories.css',
})
export class Categories implements OnInit {
  private readonly categoriesService = inject(CategoriesService);
  protected readonly categories = signal<CategoryResponse[]>([]);

  protected readonly showCreateForm = signal<boolean>(false);
  ngOnInit(): void {
    this.categoriesService.getCategories().subscribe((categories) => {
      this.categories.set(categories);
    });
  }

  protected onCategoryCreated(category: CategoryResponse): void {
    console.log('Родительский компонент:', category);

    this.categories.update((categories) => [...categories, category]);
    console.log('Состояние сигнала:', this.categories());
    this.showCreateForm.set(false);
  }

  protected onShowCreateForm(): void {
    this.showCreateForm.set(true);
  }
}
