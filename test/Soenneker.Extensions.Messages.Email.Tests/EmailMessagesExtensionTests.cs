using Soenneker.Tests.HostedUnit;

namespace Soenneker.Extensions.Messages.Email.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class EmailMessagesExtensionTests : HostedUnitTest
{
    public EmailMessagesExtensionTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }

    [Test]
    public async System.Threading.Tasks.Task Collection_tokens_match_the_existing_string_conversion()
    {
        var message = new Soenneker.Messages.Email.EmailMessage
        {
            Id = "id", Queue = "queue", Sender = "sender", Type = "type", CreatedAt = default,
            Subject = "subject", To = ["a@example.org"], Format = default!, Priority = default!,
            Tokens = new() { ["key"] = "value" }
        };

        var tokens = message.ToTokenDictionary();
        await Assert.That(tokens.Count).IsEqualTo(13);
        await Assert.That(tokens["to"]).IsEqualTo(System.Convert.ToString((object)message.To));
        await Assert.That(tokens["tokens"]).IsEqualTo(System.Convert.ToString((object)message.Tokens));
        await Assert.That(tokens["cc"]).IsEqualTo(System.Convert.ToString((object?)message.Cc));
    }
}
