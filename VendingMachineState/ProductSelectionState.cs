using System;

namespace VendingMachineState
{
    public class ProductSelectionState : VendingMachineState
    {
        public ProductSelectionState(VendingMachine context) : base(context)
        {
        }

        public override void InsertMoney(decimal amount)
        {
            if (amount > 0)
            {
                _context.AddMoney(amount);
                Console.WriteLine("Additional money added.");
            }
        }

        public override void SelectProduct(string productId)
        {
            if (_context.Products.ContainsKey(productId))
            {
                var product = _context.Products[productId];

                if (product.Quantity <= 0)
                {
                    Console.WriteLine($"Sorry, {product.Name} is out of stock.");
                    return;
                }

                if (_context.InsertedMoney >= product.Price)
                {
                    _context.SetSelectedProduct(productId);
                    _context.ChangeState(new DispensingState(_context));
                    _context.DispenseProduct();
                }
                else
                {
                    decimal needed = product.Price - _context.InsertedMoney;
                    Console.WriteLine($"Insufficient funds. You need {needed:C} more for {product.Name}.");
                    Console.WriteLine("Please insert more money or cancel the transaction.");
                }
            }
            else
            {
                Console.WriteLine("Product not found. Please select a valid product.");
            }
        }

        public override void DispenseProduct()
        {
            Console.WriteLine("Please select a product first.");
        }

        public override void CancelTransaction()
        {
            Console.WriteLine("Transaction cancelled.");
            _context.ReturnMoney();
            _context.ChangeState(new WaitingForMoneyState(_context));
        }
    }
}