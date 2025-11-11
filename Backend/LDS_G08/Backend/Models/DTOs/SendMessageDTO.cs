namespace Backend.Models.DTOs
{
    public class SendMessageDTO
    {
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}