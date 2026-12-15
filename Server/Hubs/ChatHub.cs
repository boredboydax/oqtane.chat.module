using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mihcelle.Module.Hwavmvid.Hubs
{
    public class ChatHub : Hub
    {


        public ChatHub()
        {

        }

        [AllowAnonymous]
        public override async Task OnConnectedAsync()
        {
            Console.WriteLine("-------------------------------------");
            Console.WriteLine("connected to application hub..");
            Console.WriteLine("-------------------------------------");
            
            await base.OnConnectedAsync();
        }

        [AllowAnonymous]
        public async Task Establishapplicationconnection()
        {

        }

        [AllowAnonymous]
        public override Task OnDisconnectedAsync(Exception? exception)
        {
            return base.OnDisconnectedAsync(exception);
        }
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

    }
}
