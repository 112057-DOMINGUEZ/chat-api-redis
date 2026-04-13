namespace BDII_TP.DTOs;

public class CreateMessageDto
{
    public string SenderUserId { get; set; } = "";
    public string SenderUsername { get; set; } = "";
    public string RecipientUserId { get; set; } = "";
    public string Content { get; set; } = "";
}
