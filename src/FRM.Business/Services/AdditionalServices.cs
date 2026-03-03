using System;
using FRM.Models;
using FRM.Data.Repositories;

namespace FRM.Business.Services
{
    /// <summary>
    /// Service for investigator management
    /// </summary>
    public class InvestigatorService : IInvestigatorService
    {
        private readonly IInvestigatorRepository _investigatorRepository;

        public InvestigatorService(IInvestigatorRepository investigatorRepository)
        {
            _investigatorRepository = investigatorRepository;
        }

        public async Task<Investigator> GetInvestigatorAsync(int id)
        {
            return await _investigatorRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Investigator>> GetAllInvestigatorsAsync()
        {
            return await _investigatorRepository.GetAllAsync();
        }

        public async Task<IEnumerable<Investigator>> GetActiveInvestigatorsAsync()
        {
            return await _investigatorRepository.GetActiveInvestigatorsAsync();
        }

        public async Task<Investigator> GetByEmailAsync(string email)
        {
            return await _investigatorRepository.GetByEmailAsync(email);
        }

        public async Task<Investigator> CreateInvestigatorAsync(Investigator investigator)
        {
            investigator.CreatedDate = DateTime.UtcNow;
            investigator.IsActive = true;
            
            await _investigatorRepository.AddAsync(investigator);
            await _investigatorRepository.SaveChangesAsync();
            return investigator;
        }

        public async Task UpdateInvestigatorAsync(Investigator investigator)
        {
            await _investigatorRepository.UpdateAsync(investigator);
            await _investigatorRepository.SaveChangesAsync();
        }

        public async Task DeactivateInvestigatorAsync(int investigatorId)
        {
            var investigator = await _investigatorRepository.GetByIdAsync(investigatorId);
            if (investigator != null)
            {
                investigator.IsActive = false;
                await _investigatorRepository.UpdateAsync(investigator);
                await _investigatorRepository.SaveChangesAsync();
            }
        }
    }

    /// <summary>
    /// Service for evidence management
    /// </summary>
    public class EvidenceService : IEvidenceService
    {
        private readonly IEvidenceRepository _evidenceRepository;

        public EvidenceService(IEvidenceRepository evidenceRepository)
        {
            _evidenceRepository = evidenceRepository;
        }

        public async Task<Evidence> AddEvidenceAsync(Evidence evidence)
        {
            evidence.CreatedDate = DateTime.UtcNow;
            if (evidence.DateCollected == default)
                evidence.DateCollected = DateTime.UtcNow;
            
            await _evidenceRepository.AddAsync(evidence);
            await _evidenceRepository.SaveChangesAsync();
            return evidence;
        }

        public async Task<IEnumerable<Evidence>> GetEvidenceForCaseAsync(int caseId)
        {
            return await _evidenceRepository.GetEvidenceByCaseAsync(caseId);
        }

        public async Task<IEnumerable<Evidence>> GetEvidenceForInvestigationAsync(int investigationId)
        {
            return await _evidenceRepository.GetEvidenceByInvestigationAsync(investigationId);
        }

        public async Task UpdateEvidenceAsync(Evidence evidence)
        {
            await _evidenceRepository.UpdateAsync(evidence);
            await _evidenceRepository.SaveChangesAsync();
        }

        public async Task DeleteEvidenceAsync(int evidenceId)
        {
            await _evidenceRepository.DeleteAsync(evidenceId);
            await _evidenceRepository.SaveChangesAsync();
        }

        public async Task<string?> GenerateChainOfCustodyAsync(int evidenceId)
        {
            var evidence = await _evidenceRepository.GetByIdAsync(evidenceId);
            if (evidence == null)
                return null;

            var chainOfCustody = $"Evidence ID: {evidence.Id}\n" +
                                $"Description: {evidence.Description}\n" +
                                $"Collected By: {evidence.CollectedBy}\n" +
                                $"Date Collected: {evidence.DateCollected:yyyy-MM-dd HH:mm:ss}\n" +
                                $"Generated: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}";

            evidence.ChainOfCustody = chainOfCustody;
            await _evidenceRepository.UpdateAsync(evidence);
            await _evidenceRepository.SaveChangesAsync();

            return chainOfCustody;
        }
    }
}
