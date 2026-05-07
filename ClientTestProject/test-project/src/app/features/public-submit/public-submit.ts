import { Component, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CandidateService } from '../../core/services/candidate.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-public-submit',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './public-submit.component.html',
  styleUrls: ['./public-submit.component.css']
})
export class PublicSubmitComponent implements OnInit {
  candidateId!: number;
  githubUrl: string = '';
  notes: string = '';
  submitted = false;

  constructor(private route: ActivatedRoute, private service: CandidateService) {}

  ngOnInit(): void {
    this.candidateId = Number(this.route.snapshot.paramMap.get('id'));
  }

  submit() {
    this.service.reviewAssignment(this.candidateId, { projectUrl: this.githubUrl, notes: this.notes })
      .subscribe(() => this.submitted = true);
  }
}