
using WorkplaceAI.RAG.Models;

namespace WorkplaceAI.RAG.Data;

public static class SampleDocuments
{
    public static List<CompanyDocument> GetDocuments()
    {
        return new List<CompanyDocument>
        {
            new()
            {
                Title = "Annual Leave Policy",
                Content = """
                    Full-time employees receive 20 days of annual leave
                    per calendar year. Leave requests must be submitted
                    through the employee portal and approved by the
                    employee's manager before leave begins.
                    """
            },
            new()
            {
                Title = "Remote Work Policy",
                Content = """
                    Eligible employees may work remotely up to three
                    days per week with manager approval. Employees must
                    remain available during their agreed working hours
                    and attend required in-person meetings.
                    """
            },
            new()
            {
                Title = "IT Support Policy",
                Content = """
                    Employees must report critical IT incidents to the
                    service desk immediately by telephone. Non-critical
                    requests can be submitted through the IT support
                    portal. Employees should include error messages
                    and relevant screenshots where possible.
                    """
            },
            new()
            {
                Title = "Expense Reimbursement Policy",
                Content = """
                    Employees must submit expense claims within
                    30 calendar days of the transaction. Receipts
                    are required for all claims. The employee's
                    manager must approve the claim before payment.
                    """
            },
            new()
            {
                Title = "Employee Training Policy",
                Content = """
                    Employees may request up to 1000 Australian
                    dollars per financial year for approved
                    professional training. Requests must include
                    the course details, cost and expected benefits.
                    Manager approval is required before enrolment.
                    """
            }
        };
    }
}
