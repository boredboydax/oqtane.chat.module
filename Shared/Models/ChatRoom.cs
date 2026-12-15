using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mihcelle.Module.Hwavmvid.Models
{
    public class ChatRoom : ChatBase
    {

        public string ModuleId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string BackgroundColor { get; set; }
        public string ImageUrl { get; set; }
        public string SnapshotUrl { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public string OneVsOneId { get; set; }
        public string CreatorId { get; set; }
        
        [NotMapped] public string MessageInput { get; set; }
        [NotMapped] public int UnreadMessages { get; set; }
        [NotMapped] public bool ShowUserlist { get; set; }
        [NotMapped] public int UsersLength { get; set; }
        [NotMapped] public int ViewersLength { get; set; }
        [NotMapped] public bool Broadcasting { get; set; }
        [NotMapped] public bool Motiondetection { get; set; } = false;
        [NotMapped] public int Motiondetectionfluctation { get; set; } = 1000;

        [NotMapped] public virtual ICollection<ChatMessage> Messages { get; set; }
        [NotMapped] public virtual List<ChatUser> Users { get; set; } = new List<ChatUser>();

    }
}
