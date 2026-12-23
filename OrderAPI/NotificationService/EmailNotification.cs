using NotificationService.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService
{
    internal class EmailNotification : INotification
    {
        public async Task SendNotification()
        {
            Console.WriteLine("Email Notification");
        }
    }
}
