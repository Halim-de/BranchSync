namespace BranchSync.Models;

using System.ComponentModel.DataAnnotations;

public class DailyReportDto
{
    public string StoreId { get; set; }
    public string StoreName { get; set; }
    public string StorePhone { get; set; }
    public string StoreAddress { get; set; }
    public string Marketing { get; set; }
    public string QRCode { get; set; }
    public bool PrintQRInInvoice { get; set; }
    public decimal TotalSales { get; set; }
    public List<string> Items { get; set; }
}
