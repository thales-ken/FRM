using System;
using System.Collections.Generic;
using System.Linq;
using FRM.Models;
using Microsoft.EntityFrameworkCore;

namespace FRM.Data.Repositories
{
    /// <summary>
    /// Repository implementation for FraudCase entity
    /// </summary>
    public class FraudCaseRepository : Repository<FraudCase>, IFraudCaseRepository
    {
        public FraudCaseRepository(FRMDbContext context) : base(context) { }

        public async Task<IEnumerable<FraudCase>> GetCasesByStatusAsync(InvestigationStatus status)
        {
            return await _dbSet.Where(c => c.Status == status).ToListAsync();
        }

        public async Task<IEnumerable<FraudCase>> GetCasesByRiskLevelAsync(RiskLevel riskLevel)
        {
            return await _dbSet
                .Include(c => c.RiskAssessments)
                .Where(c => c.RiskAssessments.Any(ra => ra.RiskLevel == riskLevel))
                .ToListAsync();
        }

        public async Task<IEnumerable<FraudCase>> GetCasesByPriorityAsync(CasePriority priority)
        {
            return await _dbSet.Where(c => c.Priority == priority).ToListAsync();
        }

        public async Task<FraudCase> GetCaseWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(c => c.RiskAssessments)
                .Include(c => c.Investigations)
                .Include(c => c.Evidence)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<FraudCase>> GetOpenCasesAsync()
        {
            return await _dbSet
                .Where(c => c.Status != InvestigationStatus.Closed && c.Status != InvestigationStatus.Archived)
                .OrderBy(c => c.Priority)
                .ToListAsync();
        }
    }

    /// <summary>
    /// Repository implementation for Investigation entity
    /// </summary>
    public class InvestigationRepository : Repository<Investigation>, IInvestigationRepository
    {
        public InvestigationRepository(FRMDbContext context) : base(context) { }

        public async Task<IEnumerable<Investigation>> GetInvestigationsByCaseAsync(int caseId)
        {
            return await _dbSet
                .Where(i => i.FraudCaseId == caseId)
                .Include(i => i.Investigator)
                .ToListAsync();
        }

        public async Task<IEnumerable<Investigation>> GetInvestigationsByInvestigatorAsync(int investigatorId)
        {
            return await _dbSet
                .Where(i => i.InvestigatorId == investigatorId)
                .Include(i => i.FraudCase)
                .ToListAsync();
        }

        public async Task<IEnumerable<Investigation>> GetInvestigationsByStatusAsync(InvestigationStatus status)
        {
            return await _dbSet.Where(i => i.Status == status).ToListAsync();
        }
    }

    /// <summary>
    /// Repository implementation for RiskAssessment entity
    /// </summary>
    public class RiskAssessmentRepository : Repository<RiskAssessment>, IRiskAssessmentRepository
    {
        public RiskAssessmentRepository(FRMDbContext context) : base(context) { }

        public async Task<RiskAssessment> GetLatestAssessmentAsync(int caseId)
        {
            return await _dbSet
                .Where(ra => ra.FraudCaseId == caseId)
                .OrderByDescending(ra => ra.AssessmentDate)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<RiskAssessment>> GetAssessmentsByCaseAsync(int caseId)
        {
            return await _dbSet
                .Where(ra => ra.FraudCaseId == caseId)
                .OrderByDescending(ra => ra.AssessmentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<RiskAssessment>> GetAssessmentsByRiskLevelAsync(RiskLevel riskLevel)
        {
            return await _dbSet.Where(ra => ra.RiskLevel == riskLevel).ToListAsync();
        }
    }

    /// <summary>
    /// Repository implementation for Investigator entity
    /// </summary>
    public class InvestigatorRepository : Repository<Investigator>, IInvestigatorRepository
    {
        public InvestigatorRepository(FRMDbContext context) : base(context) { }

        public async Task<Investigator> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(i => i.Email == email);
        }

        public async Task<IEnumerable<Investigator>> GetActiveInvestigatorsAsync()
        {
            return await _dbSet.Where(i => i.IsActive).OrderBy(i => i.LastName).ToListAsync();
        }

        public async Task<IEnumerable<Investigator>> GetInvestigatorsByDepartmentAsync(string department)
        {
            return await _dbSet
                .Where(i => i.Department == department && i.IsActive)
                .OrderBy(i => i.LastName)
                .ToListAsync();
        }
    }

    /// <summary>
    /// Repository implementation for Evidence entity
    /// </summary>
    public class EvidenceRepository : Repository<Evidence>, IEvidenceRepository
    {
        public EvidenceRepository(FRMDbContext context) : base(context) { }

        public async Task<IEnumerable<Evidence>> GetEvidenceByCaseAsync(int caseId)
        {
            return await _dbSet.Where(e => e.FraudCaseId == caseId).ToListAsync();
        }

        public async Task<IEnumerable<Evidence>> GetEvidenceByInvestigationAsync(int investigationId)
        {
            return await _dbSet.Where(e => e.InvestigationId == investigationId).ToListAsync();
        }

        public async Task<IEnumerable<Evidence>> GetEvidenceByTypeAsync(string evidenceType)
        {
            return await _dbSet.Where(e => e.EvidenceType == evidenceType).ToListAsync();
        }
    }

    /// <summary>
    /// Repository implementation for Subject entity
    /// </summary>
    public class SubjectRepository : Repository<Subject>, ISubjectRepository
    {
        public SubjectRepository(FRMDbContext context) : base(context) { }

        public async Task<Subject> GetByAccountNumberAsync(string accountNumber)
        {
            return await _dbSet.FirstOrDefaultAsync(s => s.AccountNumber == accountNumber);
        }

        public async Task<Subject> GetByCustomerIdAsync(string customerId)
        {
            return await _dbSet.FirstOrDefaultAsync(s => s.CustomerId == customerId);
        }

        public async Task<Subject> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(s => s.Email == email);
        }
    }
}
