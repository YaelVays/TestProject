namespace TestProject.Entities
{
    // תחום המועמדות
    public enum TechStack
    {
        Frontend,
        Backend,
        FullStack
    }

    // סטטוס המועמד
    public enum CandidateStatus
    {
        New,
        InProcess,
        Hired,
        Rejected
    }

    // סטטוס משימת הבית
    public enum AssignmentStatus
    {
        NotSent,
        Sent,
        Submitted,
        Checked
    }

    public enum DifficultyLevel 
    { 
        Easy, 
        Medium, 
        Hard 
    }

    public enum ReviewRecommendation 
    { 
        Reject, 
        Maybe, 
        Continue, 
        StrongContinue 
    }
}
