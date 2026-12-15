import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CategoryResponse, CreateCategoryResponse } from '../models/category-response';

@Injectable({
  providedIn: 'root',
})
export class CategoriesService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5079';

  public getCategories(): Observable<CategoryResponse[]> {
    return this.http.get<CategoryResponse[]>(`${this.baseUrl}/categories`);
  }

  public createCategory(name: string): Observable<CreateCategoryResponse> {
    const body = JSON.stringify(name);
    return this.http.post<CreateCategoryResponse>(`${this.baseUrl}/categories`, body, {
      headers: {
        'Content-Type': 'application/json'
      }
    });
  }
}
