using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using Oqtane.Models;

namespace Mihcelle.Module.Hwavmvid.Models
{

    public class ChatUser : User, IAuditable
    {

        public string FrameworkUserId { get; set; }
        public string DisplayName { get; set; }
        public string UserType { get; set; }

        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }

        [NotMapped] public virtual IList<ChatConnection> Connections { get; set; }

    }
}