import { Injectable, inject } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { ActivatedRoute, Router, NavigationEnd } from '@angular/router';
import { filter, map } from 'rxjs/operators';

@Injectable({
  providedIn: 'root',
})
export class DynamicTitleService {
  private titleService = inject(Title);
  private router = inject(Router);
  private route = inject(ActivatedRoute);

  constructor() {}

  // Init method should also set the title for the first load
  init(defaultTitle) {
    this.setTitleFromRoute(defaultTitle); // Set title on initial load
    
    // Listen to router events to dynamically change the title on navigation
    this.router.events
      .pipe(
        filter(event => event instanceof NavigationEnd),
        map(() => this.getTitleFromRoute() || defaultTitle)
      )
      .subscribe((title: string) => {
        // Set the dynamic title
        this.titleService.setTitle('MaxSurvey - ' + title);
      });
  }

  // Set the title from the route, for initial page load
  private setTitleFromRoute(defaultTitle: string) {
    const title = this.getTitleFromRoute();
    this.titleService.setTitle('MaxSurvey - ' + (defaultTitle));
  }

  // Get the title from the route
  private getTitleFromRoute(): string | null {
    let route = this.route.root;
    // Loop through all the child routes to find a title in the data
    while (route.firstChild) {
      route = route.firstChild;
    }
    return route.snapshot.data['title'] || null;
  }
}
