using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace B2BManager.Core.DTOs
{
    public class OrderCreateDto
    {
        public int CompanyId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
