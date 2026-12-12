using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResumeAnalyzerBL.Shared
{
    public abstract class BaseBehaviour
    {
        public abstract Task<BaseResponse> Execute(BaseRequest theRequest);
    }
}
