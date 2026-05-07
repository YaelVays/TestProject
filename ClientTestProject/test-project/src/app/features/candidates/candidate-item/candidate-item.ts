import { Component, Input, Output, EventEmitter } from '@angular/core';
import { JobCandidate } from '../../../core/models/candidate.model';
import { CommonModule } from '@angular/common';

@Component({
  selector: '[app-candidate-item]', // משתמשים בסוגריים מרובעים כדי שזה יהיה Attribute על <tr>
  standalone: true,
  imports: [CommonModule],
  templateUrl: './candidate-item.component.html'
})
export class CandidateItemComponent {
  @Input({ required: true }) candidate!: JobCandidate;
  @Output() delete = new EventEmitter<number>();
  @Output() view = new EventEmitter<number>();

  onDelete() {
    this.delete.emit(this.candidate.id);
  }

  onView() {
    this.view.emit(this.candidate.id);
  }
}