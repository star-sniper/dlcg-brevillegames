import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink],
template: `
<nav class="navbar navbar-expand-lg navbar-dark bg-dark mb-4 shadow-sm">
  <div class="container">
    <a class="navbar-brand d-flex align-items-center gap-2" routerLink="/">
      <span class="fs-4">🎮</span> <span>Video Games Catalog</span>
    </a>
    <div class="ms-auto">
      <a routerLink="/edit" class="btn btn-primary">
        <i class="bi bi-plus-circle me-1"></i>Add Game
      </a>
    </div>
  </div>
</nav>

<div class="container pb-5">
  <router-outlet/>
</div>
`
})
export class AppComponent {}
