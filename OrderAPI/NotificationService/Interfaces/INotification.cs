using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService.Interfaces
{
    public interface INotification
    {
        public Task SendNotification();
    }
}
