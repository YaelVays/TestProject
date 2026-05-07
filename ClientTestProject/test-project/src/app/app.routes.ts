import { Routes } from '@angular/router';
import { DashboardComponent } from './features/dashboard/dashboard';
import { CandidateListComponent } from './features/candidates/candidate-list/candidate-list';
import { CandidateItemComponent } from './features/candidates/candidate-item/candidate-item';
import { ReviewFormComponent } from './features/review/review-form/review-form.component';
import { PublicSubmitComponent } from './features/public-submit/public-submit.component';

export const routes: Routes = [
  // דף הבית - דשבורד
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'dashboard', component: DashboardComponent },

  // ניהול מועמדים
  { path: 'candidates', component: CandidateListComponent },
  { path: 'add-candidate', component: CandidateItemComponent },
  { path: 'edit-candidate/:id', component: CandidateItemComponentt },
  { path: 'candidate/:id', component: CandidateDetailsComponent },

  // תהליכי מיון
  { path: 'review/:id', component: ReviewFormComponent },

  // דף ציבורי למועמד (ללא הגנת התחברות בעתיד)
  { path: 'submit-assignment/:id', component: PublicSubmitComponent },

  // נתיב לכל מקרה של שגיאה (נחזיר לדשבורד)
  { path: '**', redirectTo: 'dashboard' }
];