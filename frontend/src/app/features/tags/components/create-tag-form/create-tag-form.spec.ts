import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateTagForm } from './create-tag-form';

describe('CreateTagForm', () => {
  let component: CreateTagForm;
  let fixture: ComponentFixture<CreateTagForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
      imports: [CreateTagForm],
    }).compileComponents();

    fixture = TestBed.createComponent(CreateTagForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
