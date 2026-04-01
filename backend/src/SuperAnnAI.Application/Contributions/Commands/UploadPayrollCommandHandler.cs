using CsvHelper;
using CsvHelper.Configuration;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SuperAnnAI.Application.Common.Interfaces;
using SuperAnnAI.Application.Contributions.Models;
using SuperAnnAI.Domain.Entities;
using System.Globalization;

namespace SuperAnnAI.Application.Contributions.Commands
{
    public class UploadPayrollCommandHandler : IRequestHandler<UploadPayrollCommand, UploadPayrollResult>
    {
        private readonly ISuperAnnDbContext _context;

        public UploadPayrollCommandHandler(ISuperAnnDbContext context)
        {
            _context = context;
        }

        public async Task<UploadPayrollResult> Handle(UploadPayrollCommand request, CancellationToken cancellationToken)
        {
            var result = new UploadPayrollResult();

            try
            {
                using var reader = new StreamReader(request.FileStream);
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null,
                };

                using var csv = new CsvReader(reader, config);
                var records = csv.GetRecords<PayrollRecord>().ToList();

                // 11.5% Superannuation Guarantee
                const decimal superGuaranteeRate = 0.115m;

                foreach (var record in records)
                {
                    var employee = await _context.Employees
                        .FirstOrDefaultAsync(e => e.Email == record.Email && e.EmployerId == request.EmployerId, cancellationToken);

                    if (employee == null)
                    {
                        employee = new Employee
                        {
                            FirstName = record.FirstName,
                            LastName = record.LastName,
                            Email = record.Email,
                            Salary = record.BaseSalary,
                            MemberId = record.MemberId,
                            SuperFund = record.SuperFund,
                            EmployerId = request.EmployerId
                        };
                        _context.Employees.Add(employee);
                    }
                    else
                    {
                        // Update existing employee data
                        employee.Salary = record.BaseSalary;
                        employee.MemberId = record.MemberId;
                        employee.SuperFund = record.SuperFund;
                    }

                    // Calculate super
                    decimal calculatedSuper = (record.BaseSalary + record.Overtimepay) * superGuaranteeRate;

                    var contribution = new Contribution
                    {
                        Employee = employee,
                        Amount = calculatedSuper,
                        Quarter = request.Quarter,
                        Status = ContributionStatus.Calculated
                    };

                    _context.Contributions.Add(contribution);
                    result.TotalContributionsCalculated += calculatedSuper;
                    result.RecordsProcessed++;
                }

                await _context.SaveChangesAsync(cancellationToken);
                result.Success = true;
            }
            catch (Exception ex)
            {
                result.Success = false;
                result.Errors.Add($"Error processing CSV: {ex.Message}");
            }

            return result;
        }
    }
}
