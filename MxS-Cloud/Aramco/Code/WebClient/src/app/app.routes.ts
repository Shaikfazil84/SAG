import { Routes } from '@angular/router';
import { HomeComponent } from './pages/home/home.component';
import { ViewSurveyComponent } from './pages/home/view-survey/view-survey.component';
import { ViewChartsComponent } from './pages/home/view-charts/view-charts.component';
import { ViewReportComponent } from './pages/home/view-report/view-report.component';
import { PieChartComponent } from './pages/home/pie-chart/pie-chart.component';
import { ErrorSummaryChartsComponent } from './pages/home/error-summary-charts/error-summary-charts.component';
import { ViewErrorreportSummaryComponent } from './pages/view-errorreport-summary/view-errorreport-summary.component';

export const routes: Routes = [
  { path: '', component: HomeComponent},
  { path: 'view-surveys', component: ViewSurveyComponent},
  { path: 'view-charts', component: ViewChartsComponent},
  { path: 'view-report', component: ViewReportComponent},
  {path : 'view-errorreport-summary',component :ViewErrorreportSummaryComponent},
  { path: 'vendors-charts', component: PieChartComponent},
  { path: 'error-summary', component: ErrorSummaryChartsComponent}
];
