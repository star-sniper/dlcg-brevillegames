import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { GameFormComponent } from '../../ui/game-form/game-form.component';
import { GamesService, Game } from '../../services/game.service';

@Component({
  standalone: true,
  selector: 'app-edit-game',
  imports: [CommonModule, RouterLink, GameFormComponent],
  templateUrl: './edit-game.component.html'
})
export class EditGameComponent {
  private api = inject(GamesService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  isNew = true;
  game: Game = { title: '', genre: '', releaseYear: new Date().getFullYear(), price: 0, inStock: true };
  loading = false;
  saving = false;
  error = '';

  ngOnInit() {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isNew = false;
      this.loading = true;
      this.api.get(+idParam).subscribe({
        next: (g) => { this.game = g; this.loading = false; },
        error: (e: HttpErrorResponse) => { this.error = e?.message || 'Failed to load'; this.loading = false; }
      });
    }
  }

  onSave = (val: Game) => {
    this.saving = true;
    this.error = '';

    // ensure numeric fields are numbers
    const payload: Game = {
      ...val,
      price: +val.price,
      releaseYear: +val.releaseYear,
      id: this.isNew ? undefined : this.game.id
    };

    if (this.isNew) { //create
      this.api.create(payload).subscribe({
        next: () => this.router.navigateByUrl('/'),
        error: (e: HttpErrorResponse) => {
          const msg = e.error?.errors
            ? (Object.values(e.error.errors) as string[][]).flat().join(' ')
            : e.error?.title || e.message || 'Save failed';
          this.error = msg;
          this.saving = false;
        },
        complete: () => (this.saving = false)
      });
    } else {
      // update()
      this.api.update(payload).subscribe({
        next: () => this.router.navigateByUrl('/'),
        error: (e: HttpErrorResponse) => {
          const msg = e.error?.errors
            ? (Object.values(e.error.errors) as string[][]).flat().join(' ')
            : e.error?.title || e.message || 'Save failed';
          this.error = msg;
          this.saving = false;
        },
        complete: () => (this.saving = false)
      });
    }
  };
}
