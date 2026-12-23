using NotificationService.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService
{
    internal class SMSNotification : INotification
    {
        public async Task SendNotification()
        {
            Console.WriteLine("SMS Notification");
        }
    }
}
