using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResumeAnalyzerBL.Shared
{
    public abstract class BaseResponse
    {
        public bool BehaviorFailed { get; set; }
        public String? BehaviorErrorMessage { get; set; }
    }
}
