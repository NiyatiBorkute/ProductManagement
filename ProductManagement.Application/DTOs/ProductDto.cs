using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductManagement.Application.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string CreatedBy { get; set; } = string.Empty;
    }
}
