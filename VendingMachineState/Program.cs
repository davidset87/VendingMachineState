using System;

namespace VendingMachineState
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== VENDING MACHINE - State Pattern Demo ===\n");

            VendingMachine machine = new VendingMachine();

            
            machine.ShowProducts();

           
            TestNormalTransaction(machine);
            TestInsufficientFunds(machine);
            TestCancellation(machine);
            TestOutOfStock(machine);
            TestChangeReturn(machine);
            TestInvalidOperations(machine);

            Console.WriteLine("\n=== Demo Complete ===");
            Console.WriteLine("\nFinal stock status:");
            machine.ShowProducts();

            Console.ReadKey();
        }

        static void TestNormalTransaction(VendingMachine machine)
        {
            Console.WriteLine("--- SCENARIO 1: Normal Transaction ---");
            machine.ShowCurrentState();
            machine.InsertMoney(5.00m);
            machine.SelectProduct("COLA");
            Console.WriteLine();
        }

        static void TestInsufficientFunds(VendingMachine machine)
        {
            Console.WriteLine("--- SCENARIO 2: Insufficient Funds ---");
            machine.InsertMoney(2.00m);
            machine.SelectProduct("WATER"); 
            machine.InsertMoney(2.00m); 
            machine.SelectProduct("WATER");
            Console.WriteLine();
        }

        static void TestCancellation(VendingMachine machine)
        {
            Console.WriteLine("--- SCENARIO 3: Transaction Cancellation ---");
            machine.InsertMoney(10.00m);
            machine.CancelTransaction();
            Console.WriteLine();
        }

        static void TestOutOfStock(VendingMachine machine)
        {
            Console.WriteLine("--- SCENARIO 4: Out of Stock ---");
            
            machine.Products["CHIPS"].Quantity = 0;
            machine.InsertMoney(3.00m);
            machine.SelectProduct("CHIPS");
            Console.WriteLine();
        }

        static void TestChangeReturn(VendingMachine machine)
        {
            Console.WriteLine("--- SCENARIO 5: Change Return ---");
            machine.InsertMoney(10.00m);
            machine.SelectProduct("JUICE"); 
            Console.WriteLine();
        }

        static void TestInvalidOperations(VendingMachine machine)
        {
            Console.WriteLine("--- SCENARIO 6: Invalid Operations ---");
            machine.SelectProduct("COLA"); 
            machine.DispenseProduct(); 
            Console.WriteLine();
        }
    }
}