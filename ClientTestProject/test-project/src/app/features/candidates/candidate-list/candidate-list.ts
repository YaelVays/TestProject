import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CandidateService } from '../../../core/services/candidate.service';
import { JobCandidate, TechStack, CandidateStatus } from '../../../core/models/candidate.model';
import { Router } from '@angular/router';

@Component({
  selector: 'app-candidate-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './candidate-list.component.html',
  styleUrls: ['./candidate-list.component.css']
})
export class CandidateListComponent implements OnInit {
  candidates: JobCandidate[] = [];

  constructor(
    private candidateService: CandidateService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadCandidates();
  }

 loadCandidates(): void {
  this.candidateService.getAllCandidates().subscribe(data => {
    this.allCandidates = data;
    this.applyFilter('all'); // ברירת מחדל: הצג הכל
  });
}

  deleteCandidate(id: number): void {
    if (confirm('האם אתה בטוח שברצונך למחוק מועמד זה?')) {
      this.candidateService.deleteCandidate(id).subscribe(() => {
        this.loadCandidates(); // טעינה מחדש לאחר מחיקה
      });
    }
  }

  viewDetails(id: number): void {
    this.router.navigate(['/candidate', id]);
  }
  // הוסף משתנים לניהול הסינון
allCandidates: JobCandidate[] = []; // הרשימה המקורית
filteredCandidates: JobCandidate[] = []; // מה שמוצג בפועל
currentFilter: string = 'all';

// פונקציית הסינון המרכזית
applyFilter(filterType: string): void {
  this.currentFilter = filterType;
  
  switch (filterType) {
    case 'recommended':
      // משתמשים ב-Service שבנינו קודם לאתגר המרכזי
      this.candidateService.getRecommended().subscribe(data => {
        this.filteredCandidates = data;
      });
      break;

    case 'not-submitted':
      // סינון מקומי: רק מי שסטטוס המשימה שלו הוא NotSent או Sent (אך לא Submitted)
      this.filteredCandidates = this.allCandidates.filter(c => 
        c.homeAssignmentStatus === 0 || c.homeAssignmentStatus === 1
      );
      break;

    default: // 'all'
      this.filteredCandidates = [...this.allCandidates];
      break;
  }
}
}