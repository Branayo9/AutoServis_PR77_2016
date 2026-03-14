using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AutoServis.Entity
{
    public class Receipt
    {
        public Guid ID { get; private set; }

        public string MechanicFullName { get; private set; }

        public DateTime IssuedAt { get; private set; }

        public decimal TotalAmount { get; private set; }

        [JsonConstructor]
        public Receipt(Guid id, string mechanicFullName, DateTime issuedAt, decimal totalAmount)
        {
            ID = id;
            MechanicFullName = mechanicFullName;
            IssuedAt = issuedAt;
            TotalAmount = totalAmount;
        }

        public Receipt(User mechanic, Vehicle vehicle, decimal totalAmount)
        {
            if (!vehicle.IsServiced)
                throw new InvalidOperationException("Racun se izdaje samo servisiranim vozilima.");

            ID = Guid.NewGuid();
            MechanicFullName = $"{mechanic.Name} {mechanic.Surname}";
            IssuedAt = DateTime.Now;
            TotalAmount = totalAmount;
        }
    }
}
