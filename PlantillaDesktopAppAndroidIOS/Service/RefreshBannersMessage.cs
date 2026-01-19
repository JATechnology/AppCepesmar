using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace PlantillaDesktopAppAndroidIOS.Service
{
    public class RefreshBannersMessage : ValueChangedMessage<bool>
    {
        public RefreshBannersMessage(bool value) : base(value)
        {
        }
    }
}