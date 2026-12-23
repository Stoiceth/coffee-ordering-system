using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coffee
{

    public class OrderItem
    {
        public string Product { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public string ImagePath { get; set; }

        public double Total
        {
            get { return Price * Quantity; }
        }
    }
}
