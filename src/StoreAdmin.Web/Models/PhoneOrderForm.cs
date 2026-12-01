using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StoreAdmin.Web.Models
{
    /// <summary>A phone order as staff key it in.</summary>
    public class PhoneOrderForm
    {
        [Required, RegularExpression(@"C-\d{6}", ErrorMessage = "Customer numbers look like C-000042.")]
        public string CustomerNo { get; set; }

        [Required] public string ShipToName { get; set; }
        [Required] public string Street { get; set; }
        [Required] public string City { get; set; }
        [Required] public string Region { get; set; }
        [Required] public string PostalCode { get; set; }
        [Required, StringLength(2, MinimumLength = 2)] public string Country { get; set; } = "US";

        /// <summary>Estimated from the price list on screen; the ERP prices the order itself.</summary>
        public decimal EstimatedTotal { get; set; }

        public bool ManagerApproved { get; set; }

        public List<PhoneOrderLine> Lines { get; set; } = new List<PhoneOrderLine>();
    }

    public class PhoneOrderLine
    {
        [Required] public string Sku { get; set; }
        [Range(1, 500)] public int Quantity { get; set; } = 1;
    }
}
