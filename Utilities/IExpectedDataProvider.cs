using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResqResAPITests.Utilities
{
    public interface IExpectedDataProvider<TExpected>
    {
        TExpected Get(string testCase);
    }
}
