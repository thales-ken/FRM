using System;
using FRM.Models;
using FRM.Data.Repositories;

namespace FRM.Business.Services
{
    /// <summary>
    /// Service for fraud case management
    /// </summary>
    public class FraudCaseService : IFraudCaseService
    {
        private readonly IFraudCaseRepository _fraudCaseRepository;

        public FraudCaseService(IFraudCaseRepository fraudCaseRepository)
        {
            _fraudCaseRepository = fraudCaseRepository;
        }

        public async Task<FraudCase> CreateCaseAsync(FraudCase fraudCase)
        {
            fraudCase.CreatedDate = DateTime.UtcNow;
            fraudCase.ModifiedDate = DateTime.UtcNow;
            fraudCase.Status = InvestigationStatus.Open;
            
            // Generate case number if not provided
            if (string.IsNullOrEmpty(fraudCase.CaseNumber))
            {
                fraudCase.CaseNumber = $"FRM-{DateTime.UtcNow:yyyyMMddHHmmss}";
            }

            await _fraudCaseRepository.AddAsync(fraudCase);
            await _fraudCaseRepository.SaveChangesAsync();
            return fraudCase;
        }

        public async Task<FraudCase> GetCaseAsync(int id)
        {
            return await _fraudCaseRepository.GetCaseWithDetailsAsync(id);
        }

        public async Task<IEnumerable<FraudCase>> GetAllCasesAsync()
        {
            return await _fraudCaseRepository.GetAllAsync();
        }

        public async Task<IEnumerable<FraudCase>> GetOpenCasesAsync()
        {
            return await _fraudCaseRepository.GetOpenCasesAsync();
        }

        public async Task<IEnumerable<FraudCase>> GetCasesByStatusAsync(InvestigationStatus status)
        {
            return await _fraudCaseRepository.GetCasesByStatusAsync(status);
        }

        public async Task UpdateCaseAsync(FraudCase fraudCase)
        {
            fraudCase.ModifiedDate = DateTime.UtcNow;
            await _fraudCaseRepository.UpdateAsync(fraudCase);
            await _fraudCaseRepository.SaveChangesAsync();
        }

        public async Task CloseCaseAsync(int caseId)
        {
            var fraudCase = await _fraudCaseRepository.GetByIdAsync(caseId);
            if (fraudCase != null)
            {
                fraudCase.Status = InvestigationStatus.Closed;
                fraudCase.ModifiedDate = DateTime.UtcNow;
                await _fraudCaseRepository.UpdateAsync(fraudCase);
                await _fraudCaseRepository.SaveChangesAsync();
            }
        }

        public async Task DeleteCaseAsync(int caseId)
        {
            await _fraudCaseRepository.DeleteAsync(caseId);
            await _fraudCaseRepository.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Service for risk assessment
    /// </summary>
    public class RiskAssessmentService : IRiskAssessmentService
    {
        private readonly IRiskAssessmentRepository _riskAssessmentRepository;
        private readonly IFraudCaseRepository _fraudCaseRepository;

        public RiskAssessmentService(
            IRiskAssessmentRepository riskAssessmentRepository,
            IFraudCaseRepository fraudCaseRepository)
        {
            _riskAssessmentRepository = riskAssessmentRepository;
            _fraudCaseRepository = fraudCaseRepository;
        }

        public async Task<RiskAssessment> CreateAssessmentAsync(RiskAssessment assessment)
        {
            assessment.CreatedDate = DateTime.UtcNow;
            await _riskAssessmentRepository.AddAsync(assessment);
            await _riskAssessmentRepository.SaveChangesAsync();
            return assessment;
        }

        public async Task<RiskAssessment> GetLatestAssessmentAsync(int caseId)
        {
            return await _riskAssessmentRepository.GetLatestAssessmentAsync(caseId);
        }

        public async Task<IEnumerable<RiskAssessment>> GetAssessmentsForCaseAsync(int caseId)
        {
            return await _riskAssessmentRepository.GetAssessmentsByCaseAsync(caseId);
        }

        public async Task UpdateAssessmentAsync(RiskAssessment assessment)
        {
            await _riskAssessmentRepository.UpdateAsync(assessment);
            await _riskAssessmentRepository.SaveChangesAsync();
        }

        public async Task<RiskLevel> EvaluateRiskAsync(int caseId)
        {
            var latestAssessment = await _riskAssessmentRepository.GetLatestAssessmentAsync(caseId);
            return latestAssessment?.RiskLevel ?? RiskLevel.Low;
        }
    }

    /// <summary>
    /// Service for investigation management
    /// </summary>
    public class InvestigationService : IInvestigationService
    {
        private readonly IInvestigationRepository _investigationRepository;
        private readonly IFraudCaseRepository _fraudCaseRepository;

        public InvestigationService(
            IInvestigationRepository investigationRepository,
            IFraudCaseRepository fraudCaseRepository)
        {
            _investigationRepository = investigationRepository;
            _fraudCaseRepository = fraudCaseRepository;
        }

        public async Task<Investigation> StartInvestigationAsync(int caseId, int? investigatorId)
        {
            var investigation = new Investigation
            {
                FraudCaseId = caseId,
                InvestigatorId = investigatorId,
                Status = InvestigationStatus.Open,
                StartDate = DateTime.UtcNow,
                CreatedDate = DateTime.UtcNow,
                ModifiedDate = DateTime.UtcNow
            };

            await _investigationRepository.AddAsync(investigation);
            await _investigationRepository.SaveChangesAsync();
            return investigation;
        }

        public async Task<Investigation> GetInvestigationAsync(int id)
        {
            return await _investigationRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Investigation>> GetInvestigationsByCaseAsync(int caseId)
        {
            return await _investigationRepository.GetInvestigationsByCaseAsync(caseId);
        }

        public async Task<IEnumerable<Investigation>> GetInvestigationsByInvestigatorAsync(int investigatorId)
        {
            return await _investigationRepository.GetInvestigationsByInvestigatorAsync(investigatorId);
        }

        public async Task UpdateInvestigationAsync(Investigation investigation)
        {
            investigation.ModifiedDate = DateTime.UtcNow;
            await _investigationRepository.UpdateAsync(investigation);
            await _investigationRepository.SaveChangesAsync();
        }

        public async Task CloseInvestigationAsync(int investigationId, string findings)
        {
            var investigation = await _investigationRepository.GetByIdAsync(investigationId);
            if (investigation != null)
            {
                investigation.Status = InvestigationStatus.Closed;
                investigation.Findings = findings;
                investigation.EndDate = DateTime.UtcNow;
                investigation.ModifiedDate = DateTime.UtcNow;
                await _investigationRepository.UpdateAsync(investigation);
                await _investigationRepository.SaveChangesAsync();
            }
        }
    }
}
