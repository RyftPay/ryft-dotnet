using RyftDotNet.PayoutMethods.Request;
using RyftDotNet.Utility;
using Shouldly;
using Xunit;

namespace RyftDotNet.Tests.PayoutMethods.Request
{
    public sealed class CreatePayoutMethodRequestTest
    {
        [Fact]
        public void ToJson_ShouldIncludeDefault_WhenNominatingDefault()
        {
            var request = TestData.CreatePayoutMethodRequest();
            request.Default = true;
            JsonUtility.Serialize(request).ShouldContain("\"default\":true");
        }

        [Fact]
        public void ToJson_ShouldOmitDefault_WhenNotSet()
            => JsonUtility.Serialize(TestData.CreatePayoutMethodRequest()).ShouldNotContain("default");
    }
}
