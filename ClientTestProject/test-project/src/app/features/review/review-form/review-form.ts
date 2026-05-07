import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CandidateService } from '../../../core/services/candidate.service';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-review-form',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './review-form.component.html',
  styleUrls: ['./review-form.component.css']
})
export class ReviewFormComponent implements OnInit {
  id!: number;
  review = { codeScore: 0, architectureScore: 0, uiScore: 0, requirementsScore: 0, reviewerNotes: '', recommendation: 0 };

  constructor(private route: ActivatedRoute, private service: CandidateService, private router: Router) {}

  ngOnInit(): void {
    this.id = Number(this.route.snapshot.paramMap.get('id'));
  }

  saveReview() {
    this.service.reviewAssignment(this.id, this.review).subscribe(() => {
      this.router.navigate(['/candidates']);
    });
  }
}