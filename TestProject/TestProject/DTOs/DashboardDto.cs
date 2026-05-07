namespace TestProject.DTOs
{
    public class DashboardDto
    {
        public int TotalCandidates { get; set; }
        public Dictionary<string, int> CandidatesByStatus { get; set; }
        public int AssignmentsSent { get; set; }
        public int AssignmentsSubmitted { get; set; }
        public int LateSubmissions { get; set; }
        public double AverageFinalScore { get; set; }
    }
}
