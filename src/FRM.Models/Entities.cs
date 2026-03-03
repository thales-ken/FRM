using System;
using System.Collections.Generic;

namespace FRM.Models
{
    /// <summary>
    /// Represents a fraud case or incident
    /// </summary>
    public class FraudCase
    {
        public int Id { get; set; }
        public string CaseNumber { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public FraudType FraudType { get; set; }
        public CasePriority Priority { get; set; }
        public InvestigationStatus Status { get; set; }
        public DateTime DateReported { get; set; }
        public DateTime? DateDiscovered { get; set; }
        public string ReportedBy { get; set; }
        public string ReportedByEmail { get; set; }
        public decimal? EstimatedAmount { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }

        // Navigation properties
        public virtual List<RiskAssessment>? RiskAssessments { get; set; }
        public virtual List<Investigation>? Investigations { get; set; }
        public virtual List<Evidence>? Evidence { get; set; }
    }

    /// <summary>
    /// Represents a risk assessment for a fraud case
    /// </summary>
    public class RiskAssessment
    {
        public int Id { get; set; }
        public int FraudCaseId { get; set; }
        public RiskLevel RiskLevel { get; set; }
        public int RiskScore { get; set; } // 0-100
        public string Assessment { get; set; }
        public DateTime AssessmentDate { get; set; }
        public string AssessedBy { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation property
        public virtual FraudCase? FraudCase { get; set; }
    }

    /// <summary>
    /// Represents an investigation for a fraud case
    /// </summary>
    public class Investigation
    {
        public int Id { get; set; }
        public int FraudCaseId { get; set; }
        public int? InvestigatorId { get; set; }
        public InvestigationStatus Status { get; set; }
        public string Notes { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Findings { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }

        // Navigation properties
        public virtual FraudCase? FraudCase { get; set; }
        public virtual Investigator? Investigator { get; set; }
        public virtual List<Evidence>? Evidence { get; set; }
    }

    /// <summary>
    /// Represents an investigator or team member
    /// </summary>
    public class Investigator
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Department { get; set; }
        public bool IsActive { get; set; }
        public DateTime HireDate { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation property
        public virtual List<Investigation>? Investigations { get; set; }
    }

    /// <summary>
    /// Represents evidence related to an investigation
    /// </summary>
    public class Evidence
    {
        public int Id { get; set; }
        public int FraudCaseId { get; set; }
        public int? InvestigationId { get; set; }
        public string EvidenceType { get; set; } // Document, Video, Email, Screenshot, etc.
        public string Description { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public long? FileSize { get; set; }
        public DateTime DateCollected { get; set; }
        public string CollectedBy { get; set; }
        public bool IsDigital { get; set; }
        public string ChainOfCustody { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation properties
        public virtual FraudCase? FraudCase { get; set; }
        public virtual Investigation? Investigation { get; set; }
    }

    /// <summary>
    /// Represents a customer or subject involved in a fraud case
    /// </summary>
    public class Subject
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string AccountNumber { get; set; }
        public string CustomerId { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
