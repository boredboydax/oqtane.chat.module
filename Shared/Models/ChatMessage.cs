using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mihcelle.Module.Hwavmvid.Models
{
    public class ChatMessage : ChatBase
    {

        public string ChatHubRoomId { get; set; }
        public string ChatHubUserId { get; set; }
        public string Content { get; set; }
        public string Type { get; set; }

        [NotMapped] public virtual ChatRoom Room { get; set; }
        [NotMapped] public virtual ChatUser User { get; set; }

    }
}