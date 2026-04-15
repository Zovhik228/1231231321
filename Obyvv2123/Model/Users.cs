using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obyvv2123.Model
{
    public class Users
    {
        public int Id { get; set; }
        public string FIO { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public Users(string FIO,string Login, string Password)
        {
            this.FIO = FIO;
            this.Login = Login;
            this.Password = Password;
        }
    }
}
