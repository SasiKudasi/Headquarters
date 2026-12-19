import { Component, inject, input, OnInit, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { TagsService } from '../../services/tags-service';
import { TagResponse } from '../../models/tag-response';

@Component({
  selector: 'app-create-tag-form',
  imports: [ReactiveFormsModule],
  templateUrl: './create-tag-form.html',
  styleUrl: './create-tag-form.css',
})
export class CreateTagForm implements OnInit {

  private readonly tagsService = inject(TagsService);
  readonly tagCreated = output<TagResponse>();
  readonly tagCreationCancelled = output<void>();
  readonly editingTag = input<TagResponse | null>();
  readonly tagUpdated = output<TagResponse>();
  readonly createTagForm = new FormGroup({
    name: new FormControl('', { nonNullable: true })
  });


  ngOnInit(): void {
    const tag = this.editingTag();
    if (tag) {
      this.createTagForm.controls.name.setValue(tag.name);
    }
  }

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


  protected onSubmit(): void {
    if (this.editingTag()) {
      this.updateTag();
    } else {
      this.createTag();
    }
  }

  protected updateTag(): void {
    const id = this.editingTag()?.id;
    const name = this.createTagForm.controls.name.value || '';
    if (!id) {
      return;
    }
    this.tagsService.updateTag(id, name).subscribe(() => {
      const updatedTag: TagResponse = {
        id: id,
        name: name
      };
      this.tagUpdated.emit(updatedTag);
      this.createTagForm.reset();
    });
  }
}
