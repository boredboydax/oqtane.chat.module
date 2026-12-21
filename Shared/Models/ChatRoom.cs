using Oqtane.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mihcelle.Module.Hwavmvid.Models
{
    public class ChatRoom : ChatBase, IAuditable, IDeletable
    {

        public int ModuleId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string BackgroundColor { get; set; }
        public string ImageUrl { get; set; }
        public string SnapshotUrl { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string CreatorId { get; set; }

        public string DeletedBy { get; set; }
        public DateTime? DeletedOn { get; set; }
        public bool IsDeleted { get; set; }

        [NotMapped] public string MessageInput { get; set; }
        [NotMapped] public int UnreadMessages { get; set; }
        [NotMapped] public bool ShowUserlist { get; set; }
        [NotMapped] public int UsersLength { get; set; }

        [NotMapped] public virtual List<ChatMessage> Messages { get; set; }
        [NotMapped] public virtual List<ChatUser> Users { get; set; } = new List<ChatUser>();
        
    }
}
