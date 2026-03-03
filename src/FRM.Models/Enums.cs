namespace FRM.Models
{
    /// <summary>
    /// Enumeration for fraud risk levels
    /// </summary>
    public enum RiskLevel
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    /// <summary>
    /// Enumeration for investigation status
    /// </summary>
    public enum InvestigationStatus
    {
        Open = 1,
        InProgress = 2,
        Pending = 3,
        Closed = 4,
        Archived = 5
    }

    /// <summary>
    /// Enumeration for case priority
    /// </summary>
    public enum CasePriority
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Urgent = 4
    }

    /// <summary>
    /// Enumeration for fraud types
    /// </summary>
    public enum FraudType
    {
        IdentityTheft = 1,
        PaymentFraud = 2,
        AccountTakeover = 3,
        BenefitsFraud = 4,
        InsuranceFraud = 5,
        DocumentFraud = 6,
        Collusion = 7,
        Other = 8
    }
}
