namespace BDII_TP.DTOs;

public class MessageDto
{
    public string Id { get; set; } = "";
    public string SenderUserId { get; set; } = "";
    public string SenderUsername { get; set; } = "";
    public string RecipientUserId { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime Timestamp { get; set; }
}
