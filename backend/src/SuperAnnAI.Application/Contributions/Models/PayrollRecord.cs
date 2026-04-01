namespace SuperAnnAI.Application.Contributions.Models
{
    public class PayrollRecord
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public decimal BaseSalary { get; set; }
        public decimal Overtimepay { get; set; }
        public string SuperFund { get; set; } = string.Empty;
        public string MemberId { get; set; } = string.Empty;
    }
}
