using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mihcelle.Module.Hwavmvid.Models
{
    public class ChatConnection : ChatBase
    {

        public string ChatHubUserId { get; set; }
        public string ConnectionId { get; set; }
        public string UserAgent { get; set; }
        public string IpAddress { get; set; }
        public string Status { get; set; }

        [NotMapped] public virtual ChatUser User { get; set; }

    }
}