using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResqResAPITests.Validators.Common
{
    public interface IResponseValidator<TResponse>
    {
        void AssertUsingTestCase(TResponse response, string testCase);
    }
}
