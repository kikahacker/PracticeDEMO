using Avalonia.Controls.Notifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication4.Context
{
    internal class Helper
    {
        public static PostgresContext Database = new PostgresContext();
        
    }
}
