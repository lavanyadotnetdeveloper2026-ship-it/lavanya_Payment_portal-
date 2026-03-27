import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet],
  template: `
    <nav class="navbar">
      <div class="navbar-brand">?? Payments Portal</div>
    </nav>
    <main class="container">
      <router-outlet></router-outlet>
    </main>
  `,
  styles: [`
    .navbar { background: #1976d2; color: white; padding: 1rem 2rem; font-size: 1.3rem; font-weight: bold; }
    .container { max-width: 1100px; margin: 2rem auto; padding: 0 1rem; }
  `]
})
export class AppComponent {}
