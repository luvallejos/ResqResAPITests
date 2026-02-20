using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResqResAPITests.Validators.Common
{
    public class FieldRule
    {
        public FieldRuleType RuleType { get; set; }
        public string? Value { get; set; } = null;
    }

    public enum FieldRuleType
    {
        Equals,
        NotNull,
        Null
    }
}
