import { Component, inject, OnInit, signal } from '@angular/core';
import { TagsService } from '../../services/tags-service';
import { ReactiveFormsModule } from '@angular/forms';
import { TagResponse } from '../../models/tag-response';
import { CreateTagForm } from '../../components/create-tag-form/create-tag-form';
@Component({
  selector: 'app-tags',
  imports: [ReactiveFormsModule, CreateTagForm],
  templateUrl: './tags.html',
  styleUrl: './tags.css',
})
export class Tags implements OnInit {
  private readonly tagsService = inject(TagsService);
  protected readonly tags = signal<TagResponse[]>([]);

  protected readonly showCreateForm = signal<boolean>(false);
  ngOnInit(): void {
    this.tagsService.getTags().subscribe((tags) => {
      this.tags.set(tags);
    });
  }

  protected onTagCreated(tag: TagResponse): void {

    this.tags.update((tags) => [...tags, tag]);
    this.showCreateForm.set(false);
  }

  protected onShowCreateForm(): void {
    this.showCreateForm.set(true);
  }

  protected onDeleteTag(id: string): void {
    this.tagsService.deleteTag(id).subscribe(() => {
      this.tags.update((tags) => tags.filter((tag) => tag.id !== id));
    });
  }

  protected onTagCreationCancelled(): void {
    this.showCreateForm.set(false);
  }
}
