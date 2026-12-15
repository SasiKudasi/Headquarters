import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateCategoryForm } from './create-category-form';

describe('CreateCategoryForm', () => {
  let component: CreateCategoryForm;
  let fixture: ComponentFixture<CreateCategoryForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CreateCategoryForm],
    }).compileComponents();

    fixture = TestBed.createComponent(CreateCategoryForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
