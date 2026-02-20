
namespace ResqResAPITests.Utilities
{
    public class EmbeddedJsonExpectedDataProvider<TExpected> : IExpectedDataProvider<TExpected>
    {
        private readonly IReadOnlyDictionary<string, TExpected> _data;

        public EmbeddedJsonExpectedDataProvider(string fileName)
        {
            _data = ResourcesHelper.GetEmbeddedResourceFromCommon<Dictionary<string, TExpected>>("TestData", fileName);
        }

        public TExpected Get(string testCase) => _data[testCase];
    }
}
