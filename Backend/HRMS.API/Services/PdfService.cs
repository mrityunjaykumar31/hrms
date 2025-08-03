using HRMS.API.DTOs;

namespace HRMS.API.Services
{
    public class PdfService : IPdfService
    {
        public async Task<byte[]> GeneratePayslipPdfAsync(PayslipDto payslip)
        {
            // Placeholder implementation - in real app use DinkToPdf or similar
            var html = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; margin: 20px; }}
                        .header {{ text-align: center; border-bottom: 2px solid #333; padding-bottom: 10px; }}
                        .section {{ margin: 20px 0; }}
                        table {{ width: 100%; border-collapse: collapse; }}
                        th, td {{ border: 1px solid #ddd; padding: 8px; text-align: left; }}
                        th {{ background-color: #f2f2f2; }}
                    </style>
                </head>
                <body>
                    <div class='header'>
                        <h1>PAYSLIP</h1>
                        <p>Pay Period: {payslip.PayPeriod:MMMM yyyy}</p>
                    </div>
                    
                    <div class='section'>
                        <h3>Employee Information</h3>
                        <table>
                            <tr><td><strong>Name:</strong></td><td>{payslip.EmployeeName}</td></tr>
                            <tr><td><strong>Employee ID:</strong></td><td>{payslip.EmployeeId}</td></tr>
                            <tr><td><strong>Department:</strong></td><td>{payslip.Department}</td></tr>
                            <tr><td><strong>Position:</strong></td><td>{payslip.Position}</td></tr>
                        </table>
                    </div>
                    
                    <div class='section'>
                        <h3>Salary Details</h3>
                        <table>
                            <tr><th>Component</th><th>Amount</th></tr>
                            <tr><td>Basic Salary</td><td>${payslip.BasicSalary:N2}</td></tr>
                            <tr><td>HRA</td><td>${payslip.HRA:N2}</td></tr>
                            <tr><td>Bonus</td><td>${payslip.Bonus:N2}</td></tr>
                            <tr><td><strong>Gross Pay</strong></td><td><strong>${payslip.BasicSalary + payslip.HRA + payslip.Bonus:N2}</strong></td></tr>
                            <tr><td>Deductions</td><td>-${payslip.Deductions:N2}</td></tr>
                            <tr><td>Tax</td><td>-${payslip.TaxAmount:N2}</td></tr>
                            <tr><td><strong>Net Pay</strong></td><td><strong>${payslip.NetPay:N2}</strong></td></tr>
                        </table>
                    </div>
                    
                    <div class='section'>
                        <p><strong>Generated on:</strong> {payslip.GeneratedAt:dd/MM/yyyy HH:mm}</p>
                    </div>
                </body>
                </html>";

            return await Task.FromResult(System.Text.Encoding.UTF8.GetBytes(html));
        }

        public async Task<byte[]> GeneratePayrollReportPdfAsync(PayrollSummaryDto summary, List<PayrollDto> payrolls)
        {
            // Placeholder implementation
            var html = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; margin: 20px; }}
                        .header {{ text-align: center; border-bottom: 2px solid #333; padding-bottom: 10px; }}
                        .section {{ margin: 20px 0; }}
                        table {{ width: 100%; border-collapse: collapse; }}
                        th, td {{ border: 1px solid #ddd; padding: 8px; text-align: left; }}
                        th {{ background-color: #f2f2f2; }}
                    </style>
                </head>
                <body>
                    <div class='header'>
                        <h1>PAYROLL REPORT</h1>
                        <p>Pay Period: {summary.PayPeriod:MMMM yyyy}</p>
                    </div>
                    
                    <div class='section'>
                        <h3>Summary</h3>
                        <table>
                            <tr><td><strong>Total Employees:</strong></td><td>{summary.TotalEmployees}</td></tr>
                            <tr><td><strong>Total Basic Salary:</strong></td><td>${summary.TotalBasicSalary:N2}</td></tr>
                            <tr><td><strong>Total HRA:</strong></td><td>${summary.TotalHRA:N2}</td></tr>
                            <tr><td><strong>Total Bonus:</strong></td><td>${summary.TotalBonus:N2}</td></tr>
                            <tr><td><strong>Total Deductions:</strong></td><td>${summary.TotalDeductions:N2}</td></tr>
                            <tr><td><strong>Total Net Pay:</strong></td><td>${summary.TotalNetPay:N2}</td></tr>
                        </table>
                    </div>
                </body>
                </html>";

            return await Task.FromResult(System.Text.Encoding.UTF8.GetBytes(html));
        }

        public async Task<byte[]> GenerateAttendanceReportPdfAsync(List<AttendanceReportDto> attendance)
        {
            // Placeholder implementation
            var html = $@"
                <html>
                <head>
                    <style>
                        body {{ font-family: Arial, sans-serif; margin: 20px; }}
                        .header {{ text-align: center; border-bottom: 2px solid #333; padding-bottom: 10px; }}
                        .section {{ margin: 20px 0; }}
                        table {{ width: 100%; border-collapse: collapse; }}
                        th, td {{ border: 1px solid #ddd; padding: 8px; text-align: left; }}
                        th {{ background-color: #f2f2f2; }}
                    </style>
                </head>
                <body>
                    <div class='header'>
                        <h1>ATTENDANCE REPORT</h1>
                    </div>
                    
                    <div class='section'>
                        <h3>Attendance Details</h3>
                        <table>
                            <tr>
                                <th>Employee</th>
                                <th>Date</th>
                                <th>Clock In</th>
                                <th>Clock Out</th>
                                <th>Total Hours</th>
                                <th>Status</th>
                            </tr>
                            {string.Join("", attendance.Select(a => $@"
                                <tr>
                                    <td>{a.EmployeeName}</td>
                                    <td>{a.Date:dd/MM/yyyy}</td>
                                    <td>{a.ClockInTime?.ToString("HH:mm") ?? "N/A"}</td>
                                    <td>{a.ClockOutTime?.ToString("HH:mm") ?? "N/A"}</td>
                                    <td>{a.TotalHours?.ToString(@"hh\:mm") ?? "N/A"}</td>
                                    <td>{(a.IsPresent ? "Present" : "Absent")}</td>
                                </tr>"))}
                        </table>
                    </div>
                </body>
                </html>";

            return await Task.FromResult(System.Text.Encoding.UTF8.GetBytes(html));
        }
    }
} 