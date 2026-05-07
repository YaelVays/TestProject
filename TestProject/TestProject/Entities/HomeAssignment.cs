namespace TestProject.Entities
{
    public class HomeAssignment
    {
        // פרטי המשימה (ממנהל)
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public DifficultyLevel Difficulty { get; set; }
        public DateTime? SentDate { get; set; }

        // פרטי ההגשה (מהמועמד)
        public string ProjectUrl { get; set; }
        public string CandidateNotes { get; set; }
        public DateTime? SubmissionDate { get; set; }
        public bool IsLate { get; set; }

        // פרטי בדיקה (מהבודק)
        public int CodeScore { get; set; }         // 0-100
        public int ArchitectureScore { get; set; } // 0-100
        public int UiScore { get; set; }           // 0-100
        public int RequirementsScore { get; set; } // 0-100
        public string ReviewerNotes { get; set; }
        public double FinalScore { get; set; }
        public ReviewRecommendation Recommendation { get; set; }
    }
}
