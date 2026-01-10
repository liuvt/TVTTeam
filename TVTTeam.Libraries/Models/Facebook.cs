namespace TVTTeam.Libraries.Models;

public class Facebook
{
}

public class FacebookWebhookRequest
{
    public List<Entry> Entry { get; set; }
}

public class Entry
{
    public List<Messaging> Messaging { get; set; }
}

public class Messaging
{
    public Sender Sender { get; set; }
    public Message Message { get; set; }
}

public class Sender
{
    public string Id { get; set; }
}

public class Message
{
    public string Text { get; set; }
}
