using TestProject.DTOs;
using TestProject.Entities;
using TestProject.Repositories;

namespace TestProject.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly ICandidateRepository _repository;

        public CandidateService(ICandidateRepository repository)
        {
            _repository = repository;
        }

        // --- CRUD בסיסי ---

        public async Task<IEnumerable<JobCandidate>> GetAllCandidatesAsync() =>
            await _repository.GetAllAsync();

        public async Task<JobCandidate> GetCandidateByIdAsync(int id) =>
            await _repository.GetByIdAsync(id);

        public async Task AddCandidateAsync(JobCandidate candidate) =>
            await _repository.AddAsync(candidate);

        public async Task UpdateCandidateAsync(JobCandidate candidate) =>
            await _repository.UpdateAsync(candidate);

        public async Task DeleteCandidateAsync(int id) =>
            await _repository.DeleteAsync(id);

        // --- חיפושים וסינונים ---

        public async Task<JobCandidate> GetCandidateByEmailAsync(string email) =>
            await _repository.GetByEmailAsync(email);

        public async Task<IEnumerable<JobCandidate>> GetCandidatesByStackAsync(TechStack stack) =>
            await _repository.GetByStackAsync(stack);

        public async Task<IEnumerable<JobCandidate>> GetCandidatesByStatusAsync(CandidateStatus status) =>
            await _repository.GetByStatusAsync(status);

        public async Task<IEnumerable<HomeAssignment>> GetAllAssignmentsAsync() =>
            await _repository.GetAllAssignmentsAsync();


        // --- לוגיקה עסקית מורכבת ---

        public async Task SendAssignmentAsync(int candidateId, string title, string description, DateTime dueDate, DifficultyLevel difficulty)
        {
            var candidate = await _repository.GetByIdAsync(candidateId);
            if (candidate == null) throw new Exception("Candidate not found");

            candidate.Assignment.Title = title;
            candidate.Assignment.Description = description;
            candidate.Assignment.DueDate = dueDate;
            candidate.Assignment.Difficulty = difficulty;
            candidate.Assignment.SentDate = DateTime.Now;

            candidate.HomeAssignmentStatus = AssignmentStatus.Sent;

            await _repository.UpdateAsync(candidate);
        }

        public async Task SubmitAssignmentAsync(int candidateId, string projectUrl, string notes)
        {
            var candidate = await _repository.GetByIdAsync(candidateId);
            if (candidate == null) throw new Exception("Candidate not found");

            // וידוא שלא הוגש בעבר
            if (candidate.HomeAssignmentStatus == AssignmentStatus.Submitted)
                throw new Exception("Assignment already submitted");

            candidate.Assignment.ProjectUrl = projectUrl;
            candidate.Assignment.CandidateNotes = notes;
            candidate.Assignment.SubmissionDate = DateTime.Now;

            // חישוב איחור
            candidate.Assignment.IsLate = candidate.Assignment.SubmissionDate > candidate.Assignment.DueDate;

            candidate.HomeAssignmentStatus = AssignmentStatus.Submitted;
            candidate.Status = CandidateStatus.InProcess;

            await _repository.UpdateAsync(candidate);
        }

        public async Task ReviewAssignmentAsync(int candidateId, HomeAssignment reviewData)
        {
            var candidate = await _repository.GetByIdAsync(candidateId);
            if (candidate == null) throw new Exception("Candidate not found");

            var a = candidate.Assignment;

            // 1. עדכון נתוני הבדיקה
            a.CodeScore = reviewData.CodeScore;
            a.ArchitectureScore = reviewData.ArchitectureScore;
            a.UiScore = reviewData.UiScore;
            a.RequirementsScore = reviewData.RequirementsScore;
            a.ReviewerNotes = reviewData.ReviewerNotes;
            a.Recommendation = reviewData.Recommendation;

            // 2. חישוב הציון לפי השקלול שנדרש במבחן
            double score = (a.CodeScore * 0.4) +
                           (a.ArchitectureScore * 0.3) +
                           (a.RequirementsScore * 0.2) +
                           (a.UiScore * 0.1);

            // 3. הפחתת נקודות על איחור (בונוס/קנס לוגי)
            if (a.IsLate)
            {
                score -= 10;
            }

            // 4. הבטחה שהציון לא ירד מתחת ל-0 ושמירתו בשדה החדש
            a.FinalScore = Math.Max(0, score);

            // 5. עדכון סטטוסים
            candidate.HomeAssignmentStatus = AssignmentStatus.Checked;

            await _repository.UpdateAsync(candidate);
        }
        public async Task<IEnumerable<JobCandidate>> GetRecommendedCandidatesAsync()
        {
            var allCandidates = await _repository.GetAllAsync();

            // נסנן רק כאלו שעברו בדיקה (Checked) ויש להם ציון
            var recommended = allCandidates
                .Where(c => c.HomeAssignmentStatus == AssignmentStatus.Checked)
                .OrderByDescending(c =>
                {
                    // --- אלגוריתם השקלול ---
                    double rank = c.Assignment.FinalScore;

                    // בונוס על המלצת בודק חזקה
                    if (c.Assignment.Recommendation == ReviewRecommendation.StrongContinue) rank += 20;
                    if (c.Assignment.Recommendation == ReviewRecommendation.Continue) rank += 10;
                    if (c.Assignment.Recommendation == ReviewRecommendation.Reject) rank -= 50;

                    // בונוס קטן על שנות ניסיון (ניסיון רלוונטי מוסיף לדירוג)
                    rank += (c.YearsOfExperience * 2);

                    // קנס נוסף על איחור מעבר להורדה בציון הגולמי
                    if (c.Assignment.IsLate) rank -= 5;

                    return rank;
                })
                .ToList();

            return recommended;
        }
        public async Task<DashboardDto> GetDashboardStatsAsync()
        {
            var all = await _repository.GetAllAsync(); // מחזיר רק את מי שלא מחוק
            var assignments = all.Select(c => c.Assignment).Where(a => a != null).ToList();

            return new DashboardDto
            {
                TotalCandidates = all.Count(),

                // חלוקה לפי סטטוסים
                CandidatesByStatus = all.GroupBy(c => c.Status.ToString())
                                        .ToDictionary(g => g.Key, g => g.Count()),

                AssignmentsSent = all.Count(c => c.HomeAssignmentStatus >= AssignmentStatus.Sent),

                AssignmentsSubmitted = all.Count(c => c.HomeAssignmentStatus >= AssignmentStatus.Submitted),

                LateSubmissions = assignments.Count(a => a.IsLate),

                // ממוצע ציונים רק עבור מי שנבדק
                AverageFinalScore = assignments.Where(a => a.FinalScore > 0)
                                               .Select(a => a.FinalScore)
                                               .DefaultIfEmpty(0)
                                               .Average()
            };
        }
    }
}