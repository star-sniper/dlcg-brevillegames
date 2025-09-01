import { Component, inject } from '@angular/core';
import { CommonModule, DecimalPipe } from '@angular/common';   
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { GamesService, Game } from '../../services/game.service';

@Component({
  standalone: true,
  selector: 'app-browse',
  imports: [CommonModule, FormsModule, RouterLink, DecimalPipe], 
  templateUrl: './browse.component.html'
})
export class BrowseComponent {
  private api = inject(GamesService);

  games: Game[] = [];
  search = '';
  sort = '';
  loading = true;
  error = '';

  ngOnInit() { this.load(); }

  load() {
    this.loading = true;
    this.error = '';
    this.api.list({ search: this.search, sort: this.sort }).subscribe({
      next: g => { this.games = g; this.loading = false; },
      error: e => { this.error = e?.message || 'Failed to load'; this.loading = false; }
    });
  }
}
