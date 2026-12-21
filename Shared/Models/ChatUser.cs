using Oqtane.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mihcelle.Module.Hwavmvid.Models
{

    public class ChatUser : User, IAuditable, IDeletable
    {

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int FrameworkUserId { get; set; }
        public int RoomId { get; set; }
        public string FrameworkUsername { get; set; }
        public string UserType { get; set; }


        [NotMapped] public virtual ChatRoom Room { get; set; }
        [NotMapped] public virtual List<ChatConnection> Connections { get; set; }
        [NotMapped] public virtual List<ChatMessage> Messages { get; set; }
    }
}