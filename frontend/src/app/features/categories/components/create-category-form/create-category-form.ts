import { Component, inject, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { CategoriesService } from '../../services/categories-service';
import { CategoryResponse } from '../../models/category-response';

@Component({
  selector: 'app-create-category-form',
  imports: [ReactiveFormsModule],
  templateUrl: './create-category-form.html',
  styleUrl: './create-category-form.css',
})
export class CreateCategoryForm {
  private readonly categoriesService = inject(CategoriesService);
  readonly categoryCreated = output<CategoryResponse>();
  readonly createCategoryForm = new FormGroup({
    name: new FormControl('', { nonNullable: true })
  });


  protected createCategory(): void {
    const name = this.createCategoryForm.controls.name.value || '';
    this.categoriesService.createCategory(name).subscribe((response) => {
      const newCategory: CategoryResponse = {
        id: response.id,
        name: name
      };
      console.log('Дочерний компонент:', newCategory);
      this.categoryCreated.emit(newCategory);
      console.log('После emit');
      this.createCategoryForm.reset();
    });
  }
}
