import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { TagResponse, CreateTagResponse } from '../models/tag-response';

@Injectable({
  providedIn: 'root',
})
export class TagsService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5079';

  public getTags(): Observable<TagResponse[]> {
    return this.http.get<TagResponse[]>(`${this.baseUrl}/tags`);
  }

  public createTag(name: string): Observable<CreateTagResponse> {
    const body = JSON.stringify(name);
    return this.http.post<CreateTagResponse>(`${this.baseUrl}/tags`, body, {
      headers: {
        'Content-Type': 'application/json'
      }
    });
  }

  public deleteTag(id: string): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/tags/${id}`);
  }

  public updateTag(id: string, name: string): Observable<void> {
    const body = JSON.stringify(name);
    return this.http.put<void>(`${this.baseUrl}/tags/${id}`, body, {
      headers: {
        'Content-Type': 'application/json'
      }
    });
  }
}
