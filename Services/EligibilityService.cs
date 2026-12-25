using Microsoft.EntityFrameworkCore;
using UnivManagement.Data;
using UnivManagement.Models;

namespace UnivManagement.Services
{
    public class EligibilityService : IEligibilityService
    {
        private readonly UniversityDbContext _context;

        public EligibilityService(UniversityDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsEligibleAsync(ServiceRequestCatalogItem item, int? studentId)
        {
            // A service without a rule can be asked by anyone
            if (item.EligibilityRule == EligibilityRule.None)
            {
                return true;
            }

            // The rules need a student
            if (studentId == null)
            {
                return false;
            }

            // AllCoursesCompleted: at least one course enrolment and all of them graduated
            var enrolments = _context.InscrCourse.Where(i => i.StudentId == studentId);

            return await enrolments.AnyAsync()
                && !await enrolments.AnyAsync(i => i.DateGrad == null);
        }
    }
}
