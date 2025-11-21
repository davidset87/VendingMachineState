using System;

namespace VendingMachineState
{
    public abstract class VendingMachineState
    {
        protected VendingMachine _context;

        protected VendingMachineState(VendingMachine context)
        {
            _context = context;
        }

        public abstract void InsertMoney(decimal amount);
        public abstract void SelectProduct(string productId);
        public abstract void DispenseProduct();
        public abstract void CancelTransaction();
    }
}