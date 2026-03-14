using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Repository
{
    public interface IReceiptRepository
    {
        void AddReceipt(Receipt receipt);

        List<Receipt> GetReceiptList();
    }
}
