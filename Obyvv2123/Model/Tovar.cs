using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Obyvv2123.Model
{
   public class Tovar
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Ed {  get; set; }
        public double Price { get; set; }
        public int ProviderId { get; set; }
        public int CategoryId { get; set; }
        public double Discount {  get; set; }
        public int Amout { get; set; }
        public string Opisanie {  get; set; }
        public string Photo {  get; set; }
        public Provider Provider { get; set; }
        public Category Category { get; set; }

  

        public Tovar(string Name,string Ed,double Price,int ProviderId,int CategoryId,double Discount, int Amount,string Opisanie,string Photo)
        {
            this.Name = Name;
            this.Ed = Ed;
            this.Price = Price;
            this.ProviderId = ProviderId;
            this.CategoryId = CategoryId;
            this.Discount = Discount;
            this.Amout = Amount;
            this.Opisanie = Opisanie;
            this.Photo = Photo;
        }

    }
}
