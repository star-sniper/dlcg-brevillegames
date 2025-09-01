import { Component, EventEmitter, Input, Output } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';

@Component({
  selector: 'app-game-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  template: `
<form [formGroup]="form" (ngSubmit)="submit.emit(form.value)">
  <div class="row g-3">
    <div class="col-md-6">
      <label class="form-label">Title</label>
      <input class="form-control" formControlName="title" required>

      @if (form.controls.title.invalid && form.controls.title.touched) {
        <div class="form-text text-danger">
          Required; max 100 chars.
        </div>
      }
    </div>

    <div class="col-md-3">
      <label class="form-label">Genre</label>
      <input class="form-control" formControlName="genre">
    </div>

    <div class="col-md-3">
      <label class="form-label">Release Year</label>
      <input type="number" min="1970" max="2100" class="form-control" formControlName="releaseYear">
    </div>

    <div class="col-md-3">
      <label class="form-label">Price</label>
      <div class="input-group">
        <span class="input-group-text">$</span>
        <input type="number" min="0" step="0.01" class="form-control" formControlName="price">
      </div>
    </div>

    <div class="col-md-3 d-flex align-items-center">
      <div class="form-check mt-4">
        <input id="instock" class="form-check-input" type="checkbox" formControlName="inStock">
        <label for="instock" class="form-check-label">In Stock</label>
      </div>
    </div>
  </div>

  <div class="mt-4 d-flex gap-2">
    <button class="btn btn-primary" type="submit" [disabled]="form.invalid || saving">
      <i class="bi bi-save me-1"></i>{{ saving ? 'Saving…' : 'Save' }}
    </button>
  </div>
</form>
`
})
export class GameFormComponent {
  @Input() set model(v: any) { if (v) this.form.patchValue(v); }
  @Input() saving = false;
  @Output() submit = new EventEmitter<any>();

  form = new FormBuilder().group({
    id: [undefined as number | undefined],
    title: ['', [Validators.required, Validators.maxLength(100)]],
    genre: ['', [Validators.required, Validators.maxLength(50)]],
    releaseYear: [new Date().getFullYear(), [Validators.min(1970), Validators.max(2100)]],
    price: 0,
    inStock: [true]
  });
}
