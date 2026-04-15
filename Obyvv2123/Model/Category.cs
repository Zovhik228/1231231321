using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obyvv2123.Model
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Category(string Name)
        {
            this.Name = Name;
        }
    }
}
