using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Canteen_PosIventory_system.Models
{
    public class Transaction
    {
        public int TransactionId { get; set; }
        public string ReceiptNo { get; set; }
        public int CashierId { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal AmountPaid { get; set; }
        public string Status { get; set; } = "Completed";

        public List<TransactionItem> Items { get; } = new List<TransactionItem>();

        public decimal TotalAmount
        {
            get { return Items.Sum(item => item.LineTotal); }
        }

        public decimal ChangeAmount
        {
            get { return AmountPaid - TotalAmount; }
        }
    }
}