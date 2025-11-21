using System;
using System.Collections.Generic;

namespace VendingMachineState
{
    public class Product
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public Product(string id, string name, decimal price, int quantity)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }

    public class VendingMachine
    {
        private VendingMachineState _currentState;
        private decimal _insertedMoney;
        private string _selectedProductId;
        private Dictionary<string, Product> _products;

        public decimal InsertedMoney => _insertedMoney;
        public Dictionary<string, Product> Products => _products;

        public VendingMachine()
        {
           
            _products = new Dictionary<string, Product>
            {
                { "COLA", new Product("COLA", "Coca-Cola", 5.00m, 10) },
                { "WATER", new Product("WATER", "Mineral Water", 3.00m, 15) },
                { "JUICE", new Product("JUICE", "Orange Juice", 4.50m, 8) },
                { "CHIPS", new Product("CHIPS", "Potato Chips", 2.50m, 12) },
                { "CANDY", new Product("CANDY", "Chocolate Bar", 2.00m, 20) }
            };

            
            _currentState = new WaitingForMoneyState(this);
            _insertedMoney = 0;
        }

        public void ChangeState(VendingMachineState newState)
        {
            _currentState = newState;
            Console.WriteLine($"State changed to: {newState.GetType().Name}");
        }

        public void InsertMoney(decimal amount)
        {
            _currentState.InsertMoney(amount);
        }

        public void SelectProduct(string productId)
        {
            _currentState.SelectProduct(productId);
        }

        public void DispenseProduct()
        {
            _currentState.DispenseProduct();
        }

        public void CancelTransaction()
        {
            _currentState.CancelTransaction();
        }

        public void AddMoney(decimal amount)
        {
            _insertedMoney += amount;
            Console.WriteLine($"Money inserted: {amount:C}. Total: {_insertedMoney:C}");
        }

        public void SetSelectedProduct(string productId)
        {
            _selectedProductId = productId;
        }

        public void ResetTransaction()
        {
            _insertedMoney = 0;
            _selectedProductId = null;
        }

        public void DispenseSelectedProduct()
        {
            if (_selectedProductId != null && _products.ContainsKey(_selectedProductId))
            {
                var product = _products[_selectedProductId];
                if (product.Quantity > 0)
                {
                    product.Quantity--;
                    Console.WriteLine($"Product dispensed: {product.Name}");

                    
                    decimal change = _insertedMoney - product.Price;
                    if (change > 0)
                    {
                        Console.WriteLine($"Change returned: {change:C}");
                    }

                    ResetTransaction();
                }
            }
        }

        public void ReturnMoney()
        {
            if (_insertedMoney > 0)
            {
                Console.WriteLine($"Money returned: {_insertedMoney:C}");
                ResetTransaction();
            }
        }

        public void ShowProducts()
        {
            Console.WriteLine("\n=== AVAILABLE PRODUCTS ===");
            foreach (var product in _products.Values)
            {
                Console.WriteLine($"{product.Id}: {product.Name} - {product.Price:C} (Stock: {product.Quantity})");
            }
            Console.WriteLine("===========================\n");
        }

        public void ShowCurrentState()
        {
            Console.WriteLine($"Current state: {_currentState.GetType().Name}, Inserted money: {_insertedMoney:C}");
        }
    }
}