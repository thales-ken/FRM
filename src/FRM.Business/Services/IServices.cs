using FRM.Models;

namespace FRM.Business.Services
{
    /// <summary>
    /// Service interface for fraud case management
    /// </summary>
    public interface IFraudCaseService
    {
        Task<FraudCase> CreateCaseAsync(FraudCase fraudCase);
        Task<FraudCase> GetCaseAsync(int id);
        Task<IEnumerable<FraudCase>> GetAllCasesAsync();
        Task<IEnumerable<FraudCase>> GetOpenCasesAsync();
        Task<IEnumerable<FraudCase>> GetCasesByStatusAsync(InvestigationStatus status);
        Task UpdateCaseAsync(FraudCase fraudCase);
        Task CloseCaseAsync(int caseId);
        Task DeleteCaseAsync(int caseId);
    }

    /// <summary>
    /// Service interface for risk assessment
    /// </summary>
    public interface IRiskAssessmentService
    {
        Task<RiskAssessment> CreateAssessmentAsync(RiskAssessment assessment);
        Task<RiskAssessment> GetLatestAssessmentAsync(int caseId);
        Task<IEnumerable<RiskAssessment>> GetAssessmentsForCaseAsync(int caseId);
        Task UpdateAssessmentAsync(RiskAssessment assessment);
        Task<RiskLevel> EvaluateRiskAsync(int caseId);
    }

    /// <summary>
    /// Service interface for investigation management
    /// </summary>
    public interface IInvestigationService
    {
        Task<Investigation> StartInvestigationAsync(int caseId, int? investigatorId);
        Task<Investigation> GetInvestigationAsync(int id);
        Task<IEnumerable<Investigation>> GetInvestigationsByCaseAsync(int caseId);
        Task<IEnumerable<Investigation>> GetInvestigationsByInvestigatorAsync(int investigatorId);
        Task UpdateInvestigationAsync(Investigation investigation);
        Task CloseInvestigationAsync(int investigationId, string findings);
    }

    /// <summary>
    /// Service interface for investigator management
    /// </summary>
    public interface IInvestigatorService
    {
        Task<Investigator> GetInvestigatorAsync(int id);
        Task<IEnumerable<Investigator>> GetAllInvestigatorsAsync();
        Task<IEnumerable<Investigator>> GetActiveInvestigatorsAsync();
        Task<Investigator> GetByEmailAsync(string email);
        Task<Investigator> CreateInvestigatorAsync(Investigator investigator);
        Task UpdateInvestigatorAsync(Investigator investigator);
        Task DeactivateInvestigatorAsync(int investigatorId);
    }

    /// <summary>
    /// Service interface for evidence management
    /// </summary>
    public interface IEvidenceService
    {
        Task<Evidence> AddEvidenceAsync(Evidence evidence);
        Task<IEnumerable<Evidence>> GetEvidenceForCaseAsync(int caseId);
        Task<IEnumerable<Evidence>> GetEvidenceForInvestigationAsync(int investigationId);
        Task UpdateEvidenceAsync(Evidence evidence);
        Task DeleteEvidenceAsync(int evidenceId);
        Task<string> GenerateChainOfCustodyAsync(int evidenceId);
    }
}
