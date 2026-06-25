using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseManagement.Domain.Enums
{
    public class Expense
    {
        public int Id { get; set; }

        public string Description { get; set; }

        public decimal Amount { get; set; }

        public DateTime ExpenseDate { get; set; }

        public int UserId { get; set; }

        public ExpenseStatus Status { get; set; }

        public int CategoryId { get; set; }
    }
}
