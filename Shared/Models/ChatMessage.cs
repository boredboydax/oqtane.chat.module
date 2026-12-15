using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mihcelle.Module.Hwavmvid.Models
{
    public class ChatMessage : ChatBase
    {

        public int ChatRoomId { get; set; }
        public int ChatUserId { get; set; }
        public string Content { get; set; }
        public string Type { get; set; }

        public string DeletedBy { get; set; }
        public DateTime? DeletedOn { get; set; }
        public bool IsDeleted { get; set; }

        [NotMapped] public virtual ChatRoom Room { get; set; }
        [NotMapped] public virtual ChatUser User { get; set; }

    }
}