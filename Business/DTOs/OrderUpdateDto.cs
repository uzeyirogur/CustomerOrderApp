using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.DTOs
{
    public class OrderUpdateDto
    {
        public string OrderNo { get; set; } =  string.Empty;
        public decimal TotalAmount { get; set; }
        public int Status { get; set; }
    }
}
