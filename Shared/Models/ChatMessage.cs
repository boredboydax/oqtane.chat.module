using Oqtane.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mihcelle.Module.Hwavmvid.Models
{
    public class ChatMessage : ChatBase, IAuditable, IDeletable
    {

        public int RoomId { get; set; }
        public int UserId { get; set; }
        public string Description { get; set; }
        public string Type { get; set; }


        [NotMapped] public virtual ChatRoom Room { get; set; }
        [NotMapped] public virtual ChatUser User { get; set; }

    }
}