using FinTrack.Domain.Entities.Account;
using FinTrack.Domain.Entities.RecordStamp;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Domain.Entities.Auth
{
    public class User : IdentityUser
    {
        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [MaxLength(50)]
        public string? LastName { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        [Required]
        public bool IsActive { get; set; } = true;

        [Required]
        public TimeStamp TimeStamp { get; set; } 

        [Required]
        public AuditStamp AuditStamp { get; set; }

        // navigation
        public ICollection<Wallet> Wallets { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public ICollection<Budget> Budgets { get; set; }
        public ICollection<Savings> Savings { get; set; }
        public ICollection<Category> Categories { get; set; }
        public ICollection<ScheduleTransaction> ScheduleTransactions { get; set; }
        public ICollection<Transfer> Transfers{ get; set; }
    }
}
