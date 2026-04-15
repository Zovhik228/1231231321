using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obyvv2123.Model
{
    public class Provider
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public Provider(string Name)
        {
            this.Name = Name;
        }
    }
}
