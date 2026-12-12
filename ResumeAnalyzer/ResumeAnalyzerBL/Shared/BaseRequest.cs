using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResumeAnalyzerBL.Shared
{
    public abstract class BaseRequest
    {
        #region Fields
        public string? BehaviorType { get; set; }
        public string? BehaviorAction { get; set; }
        public Context? context { get; set; }
        #endregion
    }
}
