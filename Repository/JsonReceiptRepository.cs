using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AutoServis.Repository
{
    public class JsonReceiptRepository : IReceiptRepository
    {
        //private const string FilePath = "Data/receipts.json" ;
        private readonly string FilePath = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "Data", "receipts.json");

        public void AddReceipt(Receipt receipt)
        {
           List<Receipt> receipts = GetReceiptList();

            receipts.Add(receipt);

            var options = new JsonSerializerOptions { WriteIndented = true};

            string jsonOutput = JsonSerializer.Serialize(receipts, options);

            File.WriteAllText(FilePath, jsonOutput);
        }

        public List<Receipt> GetReceiptList()
        {
            if(!File.Exists(FilePath))
            {
                return new List<Receipt>();
            }

            string fileContent = File.ReadAllText(FilePath);

            List<Receipt> receipts = JsonSerializer.Deserialize<List<Receipt>>(fileContent);

            if(receipts == null)
            {
                return new List<Receipt>();
            }

            return receipts;
        }

    }
}
