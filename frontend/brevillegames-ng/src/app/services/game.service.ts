import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environment/environment'

export interface Game {
  id?: number;
  title: string;
  genre?: string | null;
  releaseYear: number;
  price: number;
  inStock: boolean;
}

@Injectable({ providedIn: 'root' })
export class GamesService {
  private http = inject(HttpClient);
  private base = `${environment.apiBase}/api/games`;

  list(opts: { search?: string; sort?: string } = {}): Observable<Game[]> {
    let params = new HttpParams();
    if (opts.search) params = params.set('search', opts.search);
    if (opts.sort)   params = params.set('sort', opts.sort);
    return this.http.get<Game[]>(this.base, { params });
  }

  get(id: number)          { return this.http.get<Game>(`${this.base}/${id}`); }
  create(g: Game)          { return this.http.post<Game>(this.base, g); }
  update(g: Game)          { return this.http.put<void>(`${this.base}/${g.id}`, g); }
  remove(id: number)       { return this.http.delete<void>(`${this.base}/${id}`); }
}
