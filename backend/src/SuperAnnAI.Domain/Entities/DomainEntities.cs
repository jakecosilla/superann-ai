using System;
using System.Collections.Generic;
using SuperAnnAI.Domain.Common;

namespace SuperAnnAI.Domain.Entities
{
    public class Employer : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string BusinessNumber { get; set; } = string.Empty;
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }

    public class Employee : TenantEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public string SuperFund { get; set; } = string.Empty;
        public string MemberId { get; set; } = string.Empty;
        public Guid EmployerId { get; set; }
        public Employer? Employer { get; set; }
        public ICollection<Contribution> Contributions { get; set; } = new List<Contribution>();
    }

    public class Contribution : TenantEntity
    {
        public Guid EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public decimal Amount { get; set; }
        public string Quarter { get; set; } = string.Empty; // e.g., "2024-Q1"
        public ContributionStatus Status { get; set; }
        public DateTime? PaymentDate { get; set; }
    }

    public enum ContributionStatus
    {
        Pending,
        Calculated,
        Validated,
        Paid,
        Overdue
    }
}
