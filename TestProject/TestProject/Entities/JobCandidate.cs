namespace TestProject.Entities
{
    public class JobCandidate
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public TechStack Stack { get; set; }
        public int YearsOfExperience { get; set; }
        public string InterviewerNotes { get; set; }
        public DateTime DeadlineDate { get; set; }
        public HomeAssignment Assignment { get; set; } = new HomeAssignment();
        public CandidateStatus Status { get; set; } = CandidateStatus.New;
        public AssignmentStatus HomeAssignmentStatus { get; set; } = AssignmentStatus.NotSent;
        public bool IsDeleted { get; set; } = false;
    }
}
