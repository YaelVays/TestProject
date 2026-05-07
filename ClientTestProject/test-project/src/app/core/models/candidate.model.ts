export enum TechStack {
  Frontend = 0,
  Backend = 1,
  FullStack = 2
}

export enum CandidateStatus {
  New = 0,
  HomeAssignmentSent = 1,
  WaitingForReview = 2,
  InterviewScheduled = 3,
  Hired = 4,
  Rejected = 5
}

export enum AssignmentStatus {
  NotSent = 0,
  Sent = 1,
  Submitted = 2,
  Checked = 3
}

export interface HomeAssignment {
  title: string;
  description: string;
  difficulty: number;
  isLate: boolean;
  finalScore: number;
  githubUrl?: string;
  notes?: string;
  reviewerNotes?: string;
  recommendation?: number;
}

export interface JobCandidate {
  id: number;
  fullName: string;
  email: string;
  phone: string;
  stack: TechStack;
  yearsOfExperience: number;
  initialNotes?: string;
  status: CandidateStatus;
  homeAssignmentStatus: AssignmentStatus;
  assignment: HomeAssignment;
}

export interface DashboardStats {
  totalCandidates: number;
  candidatesByStatus: { [key: string]: number };
  assignmentsSent: number;
  assignmentsSubmitted: number;
  lateSubmissions: number;
  averageFinalScore: number;
}