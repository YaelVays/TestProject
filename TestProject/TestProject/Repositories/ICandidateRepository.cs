using TestProject.Entities;

namespace TestProject.Repositories
{
    public interface ICandidateRepository
    {
        // CRUD בסיסי
        Task<IEnumerable<JobCandidate>> GetAllAsync();
        Task<JobCandidate> GetByIdAsync(int id);
        Task AddAsync(JobCandidate candidate);
        Task UpdateAsync(JobCandidate candidate);
        Task DeleteAsync(int id);

        // פונקציות חיפוש וסינון שימושיות
        Task<IEnumerable<HomeAssignment>> GetAllAssignmentsAsync();
        Task<JobCandidate> GetByEmailAsync(string email);
        Task<IEnumerable<JobCandidate>> GetByStackAsync(TechStack stack);
        Task<IEnumerable<JobCandidate>> GetByStatusAsync(CandidateStatus status);
        Task<IEnumerable<JobCandidate>> GetByAssignmentStatusAsync(AssignmentStatus status);
    }
}
