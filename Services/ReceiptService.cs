using AutoServis.Entity;
using AutoServis.Logging;
using AutoServis.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Services
{
    public class ReceiptService : IReceiptService
    {
        private readonly IReceiptRepository receiptRepository;
        private readonly ILoggerSerivce loggerSerivce;

        private readonly IServicePricing servicePricing;


        public ReceiptService(IReceiptRepository receiptRepository, IServicePricing servicePricing, ILoggerSerivce loggerSerivce)
        {
            this.receiptRepository = receiptRepository;
            this.loggerSerivce = loggerSerivce; 
            this.servicePricing = servicePricing;
        }
        
        public Receipt IssueReceipt(User mechanic, Vehicle vehicle)
        {
            decimal totalAmount = servicePricing.CalculatePricing(vehicle);

            Receipt receipt = new Receipt(mechanic,vehicle, totalAmount);

            receiptRepository.AddReceipt(receipt);

            loggerSerivce.Log(LogType.INFO,$"Racun izdat za vozilo '{vehicle.LicensePlate}'. Mehanicar: {receipt.MechanicFullName} iznos: {receipt.TotalAmount}.");

            return receipt;
            


        }

       

        public List<Receipt> GetAllReceipts()
        {
            return receiptRepository.GetReceiptList();  
        }

        
    }
}
