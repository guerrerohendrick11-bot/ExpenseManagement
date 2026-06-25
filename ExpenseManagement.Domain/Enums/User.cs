using System;
using System.Collections.Generic;
using System.Text;

namespace ExpenseManagement.Domain.Enums
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string PasswordHash { get; set; }

        public UserRole Role { get; set; }

        public DateTime CreatedAt { get; set; }

        public int CompanyId { get; set; }
    }
}
