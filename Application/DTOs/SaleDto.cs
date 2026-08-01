using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Application.DTOs
{
    public class SaleDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; } 
        public int Quantity { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal Profit { get; set; }
    }
}
