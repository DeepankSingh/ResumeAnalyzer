using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResumeAnalyzerBL.Shared
{
    public class Context
    {
        public string? LoggedInUser { get; set; }
        public int? LoggedInUserId { get; set; }
        public string? Device { get; set; }
        public string? Client { get; set; }
        public string? ReferenceId { get; set; }
        public string? ReferenceType { get; set; }

        public int? EntityId { get; set; }
    }
}
