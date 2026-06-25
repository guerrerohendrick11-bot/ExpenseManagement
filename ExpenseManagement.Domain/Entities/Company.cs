using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseManagement.Domain.Entities
{
    public class Company
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string CompanyType { get; set; }
    }
}
