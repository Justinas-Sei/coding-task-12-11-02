using System;
using System.Threading.Tasks;

namespace AtlantisMarketplace.Domain.ExternalServices;

public class FakeEmailService
{
    public async Task SendEmail(string to, string subject, string message)
    {
        var email = "To: " + to + "Subject: " + subject + "Message: " + message;

        await Task.Delay(1000);
        Console.WriteLine(email);
    }
}