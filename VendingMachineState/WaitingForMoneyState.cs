using System;

namespace VendingMachineState
{
    public class WaitingForMoneyState : VendingMachineState
    {
        public WaitingForMoneyState(VendingMachine context) : base(context)
        {
        }

        public override void InsertMoney(decimal amount)
        {
            if (amount > 0)
            {
                _context.AddMoney(amount);
                _context.ChangeState(new ProductSelectionState(_context));
            }
            else
            {
                Console.WriteLine("Please insert a valid amount of money.");
            }
        }

        public override void SelectProduct(string productId)
        {
            Console.WriteLine("Please insert money first.");
        }

        public override void DispenseProduct()
        {
            Console.WriteLine("Please insert money and select a product first.");
        }

        public override void CancelTransaction()
        {
            Console.WriteLine("No transaction in progress.");
        }
    }
}