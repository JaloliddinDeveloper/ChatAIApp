using System;

namespace ChatAIApp.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public string UserId { get; set; } 
        public string Message { get; set; } 
        public string Response { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
