using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplierApi.Entities;

// OrderId = Order.Id in the farmer db
public class DeliveryOrder
{
    [Key]
    public int Id { get; set; }
    [Required]
    public int OrderId { get; set; }
    [Required]
    public int SupplyRequestId { get; set; }
    [Required]
    public int FarmerId { get; set; }