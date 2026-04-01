using MediatR;
using System.IO;

namespace SuperAnnAI.Application.Contributions.Commands
{
    public class UploadPayrollCommand : IRequest<UploadPayrollResult>
    {
        public Stream FileStream { get; set; }
        public string Quarter { get; set; }
        public Guid EmployerId { get; set; }

        public UploadPayrollCommand(Stream fileStream, string quarter, Guid employerId)
        {
            FileStream = fileStream;
            Quarter = quarter;
            EmployerId = employerId;
        }
    }

    public class UploadPayrollResult
    {
        public int RecordsProcessed { get; set; }
        public decimal TotalContributionsCalculated { get; set; }
        public bool Success { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
