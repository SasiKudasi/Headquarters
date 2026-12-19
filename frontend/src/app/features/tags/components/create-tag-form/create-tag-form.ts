import { Component, inject, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { TagsService } from '../../services/tags-service';
import { TagResponse } from '../../models/tag-response';

@Component({
  selector: 'app-create-tag-form',
  imports: [ReactiveFormsModule],
  templateUrl: './create-tag-form.html',
  styleUrl: './create-tag-form.css',
})
export class CreateTagForm {
  private readonly tagsService = inject(TagsService);
  readonly tagCreated = output<TagResponse>();
  readonly tagCreationCancelled = output<void>();
  readonly createTagForm = new FormGroup({
    name: new FormControl('', { nonNullable: true })
  });


  protected createTag(): void {
    const name = this.createTagForm.controls.name.value || '';
    this.tagsService.createTag(name).subscribe((response) => {
      const newTag: TagResponse = {
        id: response.id,
        name: name
      };
      this.tagCreated.emit(newTag);
      this.createTagForm.reset();
    });
  }

  protected cancel(): void {
    this.createTagForm.reset();
    this.tagCreationCancelled.emit();
  }
}
