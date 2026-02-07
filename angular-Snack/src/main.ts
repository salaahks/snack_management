import { bootstrapApplication } from '@angular/platform-browser';
import { AppComponent } from './app/app.component';
import { provideRouter } from '@angular/router';
import { routes } from './app/app.routes';
import { provideHttpClient } from '@angular/common/http';  // Ajoutez provideHttpClient ici

bootstrapApplication(AppComponent, {
  providers: [
    provideRouter(routes),       // Fournir les routes de votre application
    provideHttpClient(),          // Fournir HttpClient
  ]
})
  .catch(err => console.error(err));
