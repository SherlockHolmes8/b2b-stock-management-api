using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace B2BManager.Core.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        public virtual Company Company { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}
