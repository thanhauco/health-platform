namespace BuildingBlocks.HL7;

public class HL7Message
{
    public List<HL7Segment> Segments { get; set; } = new();
}

public class HL7Segment
{
    public string Name { get; set; }
    public List<string> Fields { get; set; }
}