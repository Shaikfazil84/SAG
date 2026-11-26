import { Route } from '@angular/router';
import { HomeComponent } from './pages/home/home.component';

export const PROTECTED_FEATURE_ROUTES: Route[] = [
    { path: '', component: HomeComponent }
]