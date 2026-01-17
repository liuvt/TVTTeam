namespace TVTTeam.Libraries.Models;
public class BananaResponse
{
    public List<Candidate>? candidates { get; set; } = new List<Candidate>();
}

public class Candidate
{
    public Content? content { get; set; } = new Content();
}

public class Content
{
    public List<Part>? parts { get; set; } = new List<Part>();
}

public class Part
{
    // Đây là nơi Google trả về ảnh
    public InlineData? inline_data { get; set; } = new InlineData();
    public string text { get; set; } = string.Empty;
}

public class InlineData
{
    public string mime_type { get; set; } = string.Empty; // Ví dụ: "image/png"
    public string data { get; set; } = string.Empty; // Đây chính là chuỗi Base64 
}