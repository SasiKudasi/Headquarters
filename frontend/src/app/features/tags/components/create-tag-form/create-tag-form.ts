import { Component, inject, input, OnInit, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { TagsService } from '../../services/tags-service';
import { TagResponse } from '../../models/tag-response';
import { ButtonModule } from 'primeng/button';


@Component({
  selector: 'app-create-tag-form',
  imports: [ReactiveFormsModule, ButtonModule],
  templateUrl: './create-tag-form.html',
  styleUrl: './create-tag-form.css',
})
export class CreateTagForm implements OnInit {

  private readonly tagsService = inject(TagsService);
  readonly tagCreated = output<TagResponse>();
  readonly tagCreationCancelled = output<void>();
  readonly editingTag = input<TagResponse | null>(null);
  readonly tagUpdated = output<TagResponse>();
  readonly createTagForm = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.minLength(2),
        Validators.maxLength(100)
      ]
    })
  });


  ngOnInit(): void {
    const tag = this.editingTag();
    if (tag) {
      this.createTagForm.controls.name.setValue(tag.name);
    }
  }

  protected createTag(): void {
    const name = this.createTagForm.controls.name.value;
    this.tagsService.createTag(name).subscribe({
      next: (response) => {
        const newTag: TagResponse = {
          id: response.id,
          name: name
        };
        this.tagCreated.emit(newTag);
        this.createTagForm.reset();
      },
      error: (error) => {
        console.log(error);
      },
      complete: () => {
        console.log('Завершено');
      }
    });
  }

  protected cancel(): void {
    this.createTagForm.reset();
    this.tagCreationCancelled.emit();
  }


  protected onSubmit(): void {
    if (this.createTagForm.invalid) {
      return;
    }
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
