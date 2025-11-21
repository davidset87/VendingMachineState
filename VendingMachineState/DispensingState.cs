using System;

namespace VendingMachineState
{
    public class DispensingState : VendingMachineState
    {
        public DispensingState(VendingMachine context) : base(context)
        {
        }

        public override void InsertMoney(decimal amount)
        {
            Console.WriteLine("Transaction in progress. Please wait.");
        }

        public override void SelectProduct(string productId)
        {
            Console.WriteLine("Transaction in progress. Please wait.");
        }

        public override void DispenseProduct()
        {
            _context.DispenseSelectedProduct();
            _context.ChangeState(new WaitingForMoneyState(_context));
        }

        public override void CancelTransaction()
        {
            Console.WriteLine("Too late to cancel - product is being dispensed.");
        }
    }
}