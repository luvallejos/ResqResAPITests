

namespace ResqResAPITests.Validators.Common
{
    public static class FieldAsserts
    {
        public static void Validate(string fieldName, string? actual, FieldRule rule)
        {
            switch (rule.RuleType)
            {
                case FieldRuleType.NotNull:
                    Assert.False(string.IsNullOrWhiteSpace(actual), $"Field '{fieldName}' should not be null/empty.");
                    break;

                case FieldRuleType.Null:
                    Assert.True(string.IsNullOrWhiteSpace(actual), $"Field '{fieldName}' should be null/empty but was '{actual}'.");
                    break;

                case FieldRuleType.Equals:
                    Assert.That(actual, Is.EqualTo(rule.Value), $"Field '{fieldName}' expected '{rule.Value}' but was '{actual}'.");
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(rule.RuleType), rule.RuleType, "Rule does not exists.");
            }
        }
    }
}
