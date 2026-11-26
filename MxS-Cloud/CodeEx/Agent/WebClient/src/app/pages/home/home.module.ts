import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HomeComponent } from './home.component';
import { RouterModule, Routes } from '@angular/router';
import { SharedModule } from 'src/app/module/shared.module';
import { SearchPipe } from 'src/app/pipes/search-filter';
import { environment } from 'src/environments/environment';
import { AppInitializerProvider } from 'src/app/services/app-initializer.service';
import { OKTA_CONFIG } from '@okta/okta-angular';
import OktaAuth from '@okta/okta-auth-js';

const routes: Routes = [
  { path: '', component: HomeComponent },
  // { matcher: CustomMatcher.customMatcher, component: JobDetailsComponent }
];


@NgModule({
  declarations: [
    HomeComponent,
    SearchPipe,
    
  ],
  imports: [
    CommonModule,
    SharedModule,
    RouterModule.forChild(routes)  
  ]
})
export class HomeModule { }
