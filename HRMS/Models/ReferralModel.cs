using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRMS.Models
{
    public class ReferralModel
    {
        public List<JobReferral> ReferralCandidates { get; set; } = new List<JobReferral>();
        public JobDetail JobDetails { get; set; }
    }
}