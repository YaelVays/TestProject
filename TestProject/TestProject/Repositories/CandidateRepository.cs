using TestProject.Entities;

namespace TestProject.Repositories
{
    public class CandidateRepository : ICandidateRepository
    {
        private readonly JsonDataContext _context;

        public CandidateRepository(JsonDataContext context)
        {
            _context = context;
        }

        // --- CRUD בסיסי ---

        // מחזיר רק מועמדים פעילים (שלא נמחקו במחיקה רכה)
        public async Task<IEnumerable<JobCandidate>> GetAllAsync()
        {
            var activeCandidates = _context.Candidates.Where(c => !c.IsDeleted);
            return await Task.FromResult(activeCandidates);
        }

        public async Task<JobCandidate> GetByIdAsync(int id)
        {
            // שולף מועמד רק אם הוא קיים וגם לא מחוק
            var candidate = _context.Candidates.FirstOrDefault(c => c.Id == id && !c.IsDeleted);
            return await Task.FromResult(candidate);
        }

        public async Task AddAsync(JobCandidate candidate)
        {
            // יצירת ID אוטומטי
            int nextId = _context.Candidates.Any() ? _context.Candidates.Max(c => c.Id) + 1 : 1;
            candidate.Id = nextId;
            candidate.IsDeleted = false; // וידוא שמועמד חדש מוגדר כפעיל

            _context.Candidates.Add(candidate);
            _context.SaveChanges();
            await Task.CompletedTask;
        }

        public async Task UpdateAsync(JobCandidate candidate)
        {
            var index = _context.Candidates.FindIndex(c => c.Id == candidate.Id);
            if (index != -1)
            {
                _context.Candidates[index] = candidate;
                _context.SaveChanges();
            }
            await Task.CompletedTask;
        }

        // מימוש מחיקה רכה
        public async Task DeleteAsync(int id)
        {
            var candidate = _context.Candidates.FirstOrDefault(c => c.Id == id && !c.IsDeleted);
            if (candidate != null)
            {
                candidate.IsDeleted = true; // סימון כמחוק
                _context.SaveChanges();
            }
            await Task.CompletedTask;
        }


        // --- חיפושים וסינונים (כולל סינון מחוקים) ---

        public async Task<IEnumerable<HomeAssignment>> GetAllAssignmentsAsync()
        {
            // מחזיר משימות רק של מועמדים שעדיין פעילים במערכת
            var assignments = _context.Candidates
                .Where(c => !c.IsDeleted && c.Assignment != null)
                .Select(c => c.Assignment);

            return await Task.FromResult(assignments);
        }

        public async Task<JobCandidate> GetByEmailAsync(string email)
        {
            var candidate = _context.Candidates.FirstOrDefault(c =>
                !c.IsDeleted &&
                c.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            return await Task.FromResult(candidate);
        }

        public async Task<IEnumerable<JobCandidate>> GetByStackAsync(TechStack stack)
        {
            var results = _context.Candidates.Where(c => !c.IsDeleted && c.Stack == stack);
            return await Task.FromResult(results);
        }

        public async Task<IEnumerable<JobCandidate>> GetByStatusAsync(CandidateStatus status)
        {
            var results = _context.Candidates.Where(c => !c.IsDeleted && c.Status == status);
            return await Task.FromResult(results);
        }

        public async Task<IEnumerable<JobCandidate>> GetByAssignmentStatusAsync(AssignmentStatus status)
        {
            var results = _context.Candidates.Where(c => !c.IsDeleted && c.HomeAssignmentStatus == status);
            return await Task.FromResult(results);
        }
        public async Task<IEnumerable<JobCandidate>> GetRecommendedCandidatesAsync()
        {
            var allCandidates = await GetAllAsync();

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
    }
}