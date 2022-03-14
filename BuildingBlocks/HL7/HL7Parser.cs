namespace BuildingBlocks.HL7;

public class HL7Parser
{
    public HL7Message Parse(string rawMessage)
    {
        var segments = rawMessage.Split('\r');
        var message = new HL7Message();
        foreach (var segment in segments)
        {
            var fields = segment.Split('|');
            message.Segments.Add(new HL7Segment { Name = fields[0], Fields = fields.Skip(1).ToList() });
        }
        return message;
    }
}