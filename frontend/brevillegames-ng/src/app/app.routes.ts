import { Routes } from '@angular/router';
import { BrowseComponent } from './pages/browse/browse.component';
import { EditGameComponent } from './pages/edit-game/edit-game.component'

export const routes: Routes = [
  { path: '', component: BrowseComponent },
  { path: 'edit', component: EditGameComponent },
  { path: 'edit/:id', component: EditGameComponent },
  { path: '**', redirectTo: '' }
];
