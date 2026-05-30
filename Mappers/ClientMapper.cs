using FinanTech.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FinanTech.DTOs;
using FinanTech.Models.Enums;

namespace FinanTech.Mappers
{
    public static class ClientMapper
    {
        public static Client ToModel(ClientDto dto)
        {
            return new Client
            {
                FullName = dto.FullName,
                AccountNumber = dto.AccountNumber,
                BankName = dto.BankName,

                Transactions = dto.Transactions.Select(t => new Transaction
                {
                    Date = DateTime.Parse(t.Date),
                    Description = t.Description,
                    Amount = t.Amount,
                    Type = MapType(t.Type)
                }).ToList()
            };
        }

        private static TransactionType MapType(string type)
        {
            return type.ToLower() switch
            {
                "deposit" => TransactionType.Deposit,
                "withdrawal" => TransactionType.Withdrawal,
                "transfer" => TransactionType.Transfer,
                "payment" => TransactionType.Payment,
                "ach" => TransactionType.ACH,
                _ => TransactionType.Payment
            };
        }
    }
}
