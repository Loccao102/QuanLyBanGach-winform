using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BanGachApp.Data.Entities;

public class ReceivablePaymentEntity
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string InvoiceCode { get; set; } = "";

    [ForeignKey(nameof(InvoiceCode))]
    public InvoiceEntity? Invoice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public DateTime PaidAt { get; set; } = DateTime.Now;

    [MaxLength(30)]
    public string PaymentMethod { get; set; } = "Tiền mặt";

    [MaxLength(500)]
    public string Note { get; set; } = "";
}