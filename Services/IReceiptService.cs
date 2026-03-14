using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Services
{
    public interface IReceiptService
    {
        Receipt IssueReceipt(User mechanic, Vehicle vehicle);

        List<Receipt> GetAllReceipts();

    }
}
