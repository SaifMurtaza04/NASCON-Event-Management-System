using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace nascon
{
    class CurrentUser
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static string Role { get; set; }
        //public static void Clear()
        //{
        //    UserID = 0;
        //    Username = null;
        //    Role = null;
        //}
    }

}
