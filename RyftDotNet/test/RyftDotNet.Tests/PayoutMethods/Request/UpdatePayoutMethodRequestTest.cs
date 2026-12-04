using RyftDotNet.PayoutMethods.Request;
using RyftDotNet.Utility;
using Shouldly;
using Xunit;

namespace RyftDotNet.Tests.PayoutMethods.Request
{
    public sealed class UpdatePayoutMethodRequestTest
    {
        [Fact]
        public void ToJson_ShouldIncludeDefault_WhenNominatingDefault()
            => JsonUtility.Serialize(new UpdatePayoutMethodRequest { Default = true })
                .ShouldBe("{\"default\":true}");

        [Fact]
        public void ToJson_ShouldOmitDefault_WhenNotSet()
            => JsonUtility.Serialize(new UpdatePayoutMethodRequest { DisplayName = "My new name" })
                .ShouldBe("{\"displayName\":\"My new name\"}");
    }
}
