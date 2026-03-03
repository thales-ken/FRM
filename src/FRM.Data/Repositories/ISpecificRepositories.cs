using FRM.Models;

namespace FRM.Data.Repositories
{
    /// <summary>
    /// Repository interface for FraudCase entity
    /// </summary>
    public interface IFraudCaseRepository : IRepository<FraudCase>
    {
        Task<IEnumerable<FraudCase>> GetCasesByStatusAsync(InvestigationStatus status);
        Task<IEnumerable<FraudCase>> GetCasesByRiskLevelAsync(RiskLevel riskLevel);
        Task<IEnumerable<FraudCase>> GetCasesByPriorityAsync(CasePriority priority);
        Task<FraudCase> GetCaseWithDetailsAsync(int id);
        Task<IEnumerable<FraudCase>> GetOpenCasesAsync();
    }

    /// <summary>
    /// Repository interface for Investigation entity
    /// </summary>
    public interface IInvestigationRepository : IRepository<Investigation>
    {
        Task<IEnumerable<Investigation>> GetInvestigationsByCaseAsync(int caseId);
        Task<IEnumerable<Investigation>> GetInvestigationsByInvestigatorAsync(int investigatorId);
        Task<IEnumerable<Investigation>> GetInvestigationsByStatusAsync(InvestigationStatus status);
    }

    /// <summary>
    /// Repository interface for RiskAssessment entity
    /// </summary>
    public interface IRiskAssessmentRepository : IRepository<RiskAssessment>
    {
        Task<RiskAssessment> GetLatestAssessmentAsync(int caseId);
        Task<IEnumerable<RiskAssessment>> GetAssessmentsByCaseAsync(int caseId);
        Task<IEnumerable<RiskAssessment>> GetAssessmentsByRiskLevelAsync(RiskLevel riskLevel);
    }

    /// <summary>
    /// Repository interface for Investigator entity
    /// </summary>
    public interface IInvestigatorRepository : IRepository<Investigator>
    {
        Task<Investigator> GetByEmailAsync(string email);
        Task<IEnumerable<Investigator>> GetActiveInvestigatorsAsync();
        Task<IEnumerable<Investigator>> GetInvestigatorsByDepartmentAsync(string department);
    }

    /// <summary>
    /// Repository interface for Evidence entity
    /// </summary>
    public interface IEvidenceRepository : IRepository<Evidence>
    {
        Task<IEnumerable<Evidence>> GetEvidenceByCaseAsync(int caseId);
        Task<IEnumerable<Evidence>> GetEvidenceByInvestigationAsync(int investigationId);
        Task<IEnumerable<Evidence>> GetEvidenceByTypeAsync(string evidenceType);
    }

    /// <summary>
    /// Repository interface for Subject entity
    /// </summary>
    public interface ISubjectRepository : IRepository<Subject>
    {
        Task<Subject> GetByAccountNumberAsync(string accountNumber);
        Task<Subject> GetByCustomerIdAsync(string customerId);
        Task<Subject> GetByEmailAsync(string email);
    }
}
