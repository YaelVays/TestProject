import { Component, OnInit } from '@angular/core';
import { CandidateService } from '../../core/services/candidate.service';
import { DashboardStats, JobCandidate } from '../../core/models/candidate.model';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  stats?: DashboardStats;
  topCandidates: JobCandidate[] = [];

  constructor(private candidateService: CandidateService) {}

  ngOnInit(): void {
    this.candidateService.getDashboardStats().subscribe(data => this.stats = data);
    this.candidateService.getRecommended().subscribe(data => this.topCandidates = data.slice(0, 5));
  }
}