using BanGachApp.Data;
using BanGachApp.Data.Entities;
using BanGachApp.Models.Invoices;
using Microsoft.EntityFrameworkCore;

namespace BanGachApp.DAL;

public class ReceivableDal
{
    public List<ReceivableDto> GetOpenReceivables(string search = "")
    {
        var q = search.Trim().ToLowerInvariant();
        using var db = new AppDbContext();
        var invoices = db.Invoices
            .Where(i => i.Type == InvoiceType.XuatHang && i.Status != InvoiceStatus.DaHuy && (i.Status == InvoiceStatus.DangNo || i.Payments.Any()))
            .Include(i => i.Payments)
            .OrderByDescending(i => i.Date)
            .AsEnumerable()
            .Select(Map)
            .Where(r => r.Outstanding > 0 || r.Payments.Count > 0)
            .Where(r => string.IsNullOrEmpty(q) || r.InvoiceCode.ToLowerInvariant().Contains(q) || r.CustomerName.ToLowerInvariant().Contains(q))
            .ToList();
        return invoices;
    }

    public List<ReceivableDto> GetPaymentHistory(string invoiceCode)
    {
        using var db = new AppDbContext();
        var invoice = db.Invoices.Include(i => i.Payments).FirstOrDefault(i => i.Code == invoiceCode);
        return invoice == null ? new List<ReceivableDto>() : new List<ReceivableDto> { Map(invoice) };
    }

    public (bool Success, string Message) RecordPayment(string invoiceCode, decimal amount, string method, string note)
    {
        if (amount <= 0) return (false, "Số tiền thu phải lớn hơn 0.");

        using var db = new AppDbContext();
        using var tx = db.Database.BeginTransaction();
        var invoice = db.Invoices.Include(i => i.Payments).FirstOrDefault(i => i.Code == invoiceCode);
        if (invoice == null) return (false, "Không tìm thấy hóa đơn.");
        if (invoice.Type != InvoiceType.XuatHang || invoice.Status == InvoiceStatus.DaHuy)
            return (false, "Hóa đơn không hợp lệ để ghi nhận công nợ.");

        var outstanding = invoice.Total - invoice.Payments.Sum(p => p.Amount);
        if (outstanding <= 0) return (false, "Hóa đơn đã thanh toán đủ.");
        if (amount > outstanding) return (false, $"Số tiền thu vượt công nợ còn lại ({outstanding:N0} VNĐ).");

        db.ReceivablePayments.Add(new ReceivablePaymentEntity
        {
            InvoiceCode = invoice.Code,
            Amount = amount,
            PaidAt = DateTime.Now,
            PaymentMethod = string.IsNullOrWhiteSpace(method) ? "Tiền mặt" : method.Trim(),
            Note = (note ?? "").Trim()
        });

        if (amount == outstanding) invoice.Status = InvoiceStatus.DaThanhToan;
        db.SaveChanges();
        tx.Commit();
        return (true, $"Đã ghi nhận thu {amount:N0} VNĐ cho hóa đơn {invoice.Code}.");
    }

    private static ReceivableDto Map(InvoiceEntity invoice)
    {
        var paid = invoice.Payments.Sum(p => p.Amount);
        return new ReceivableDto
        {
            InvoiceCode = invoice.Code,
            InvoiceDate = invoice.Date,
            CustomerId = invoice.CustomerId,
            CustomerName = invoice.CustomerName,
            InvoiceTotal = invoice.Total,
            PaidTotal = paid,
            Payments = invoice.Payments.OrderByDescending(p => p.PaidAt).Select(p => new ReceivablePaymentDto
            {
                Id = p.Id,
                Amount = p.Amount,
                PaidAt = p.PaidAt,
                PaymentMethod = p.PaymentMethod,
                Note = p.Note
            }).ToList()
        };
    }
}