using TestProject.DTOs;
using TestProject.Entities;

namespace TestProject.Services
{
    public interface ICandidateService
    {
        // CRUD וחיפושים (השתקפות מה-Repository)
        Task<IEnumerable<JobCandidate>> GetAllCandidatesAsync();
        Task<JobCandidate> GetCandidateByIdAsync(int id);
        Task AddCandidateAsync(JobCandidate candidate);
        Task UpdateCandidateAsync(JobCandidate candidate);
        Task DeleteCandidateAsync(int id);
        Task<JobCandidate> GetCandidateByEmailAsync(string email);
        Task<IEnumerable<JobCandidate>> GetCandidatesByStackAsync(TechStack stack);
        Task<IEnumerable<JobCandidate>> GetCandidatesByStatusAsync(CandidateStatus status);

        // ניהול משימות (הלוגיקה העסקית)
        Task<IEnumerable<HomeAssignment>> GetAllAssignmentsAsync();
        Task SendAssignmentAsync(int candidateId, string title, string description, DateTime dueDate, DifficultyLevel difficulty);
        Task SubmitAssignmentAsync(int candidateId, string projectUrl, string notes);
        Task ReviewAssignmentAsync(int candidateId, HomeAssignment reviewData);
        Task<IEnumerable<JobCandidate>> GetRecommendedCandidatesAsync();
        Task<DashboardDto> GetDashboardStatsAsync();
    }
}