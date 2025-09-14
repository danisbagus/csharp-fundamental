using System;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            // My first code
            Console.WriteLine("Hello World!");

            // VARIABLE
            string name = "Danis";
            Console.WriteLine(name);

            int age = 10;
            Console.WriteLine(age);

            const string gender = "MEN";
            Console.WriteLine(gender);

            Console.WriteLine("Aku " + name + " dan umurku " + age);

            int score1 = 90, score2 = 50;
            Console.WriteLine($"total score: {score1 + score2}");

            // DATA TYPE
            int price1 = 100000000;
            Console.WriteLine(price1);

            long price2 = 50000000L;
            Console.WriteLine(price2);

            float interest1 = 5.50F;
            Console.WriteLine(interest1);

            double interest2 = 5.777777777D;
            Console.WriteLine(interest2);

            bool isFixed = false;
            Console.WriteLine(isFixed);

            char grade = 'D';
            Console.WriteLine(grade);

            string bankAccount = "545243443";
            Console.WriteLine(bankAccount);

            // TYPE CASTING
            int level = 5;
            double myLevel = level; // Automatic casting
            Console.WriteLine(myLevel);

            double myLevel2 = 10.88;
            int level2 = (int)myLevel2; // Manual casting
            Console.WriteLine(level2);

            int orderID = 3343666;
            Console.WriteLine(Convert.ToString(orderID));

            // OPERATOR
            int income1 = 10, income2 = 50, income3 = 50;
            int totalIncome = income1 + income2 + income3;
            int average = totalIncome / 3;

            int dept = 30;
            int balance = totalIncome - dept;

            bool isProvite = balance > 0;
            Console.WriteLine(isProvite);

            // MATH
            int maxIncome = Math.Max(income2, income1);
            Console.WriteLine(maxIncome);

            // STRING
            string message = "Hello World!";
            Console.WriteLine(message);
            Console.WriteLine(message.Length);
            Console.WriteLine(message.ToUpper());

            string firstName = "Danis";
            string lastName = "Setiawan";

            Console.WriteLine(firstName + lastName);
            Console.WriteLine(string.Concat(firstName, lastName));
            Console.WriteLine($"My full name is: {firstName} {lastName}");

            // IF ELSE
            if (balance > 0) {
                Console.WriteLine("Success");
            }
            else if (balance == 0) {
                Console.WriteLine("Empty");
            } else {
                Console.WriteLine("Failed");
            }

            string balanceMessage = (balance > 0) ? "Success" : "Failed";
            Console.WriteLine(balanceMessage);

            // SWITCH
            switch (balance) {
                case 0:
                    Console.WriteLine("Empty");
                    break;
                case > 0:
                    Console.WriteLine("Success");
                    break;
                default:
                    Console.WriteLine("Failed");
                    break;
            }

            // WHILE LOOP
            int increment = 0;
            while (increment < 5)
            {
                Console.WriteLine(increment);
                increment++;
            }

            do
            {
                Console.WriteLine(increment);
                increment++;
            }
            while (increment < 10);

            // FOR LOOP
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(i);
            }

            // ARRAY
            string[] cities = { "Jogja", "Malang", "Surabaya" };
            foreach (string city in cities)
            {
                Console.WriteLine(city);
            }

            Console.WriteLine(cities[2]);

            Array.Sort(cities);
            foreach (string city in cities)
            {
                Console.WriteLine(city);
            }

            // METHOD
            PrintMessage();
            PrintMessage("Semoga Sukses");

            int totalBalance = getTotalBalance(new int[] { income1, income2, income3 });
            Console.WriteLine(totalBalance);

            float totalBalance2 = getTotalBalance(new float[] { 10.5f, 40.1f, 22.9f });
            Console.WriteLine(totalBalance2);

            // CLASS
            Shipment shipment = new Shipment("jne req");
            Console.WriteLine(shipment.CourierService);

            shipment.OriginAddress = "Krian";
            Console.WriteLine(shipment.OriginAddress);
              
            InstantShipment instant = new InstantShipment("gosend", "Danies");
            Console.WriteLine(instant.CourierService);
            Console.WriteLine(instant.Driver);

            shipment.getInfo();
            instant.getInfo();

            // ABSTRACT CLASS
            MyPay payment1 = new MyPay("OD-988000");
            payment1.createPayment();

            // INTERFACE
            OrderOnline order1 = new OrderOnline();
            order1.createOrder();

            // EXEPTIONS
            getFirstIncome(new int[] {});
        }

        static void PrintMessage(string message = "Hello") {
            Console.WriteLine(message);
        }

        static int getTotalBalance(int[] nums)
        {
            int total = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                total += nums[i];
            }
            return total;
        }

        static float getTotalBalance(float[] nums)
        {
            float total = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                total += nums[i];
            }
            return total;
        }

        static void getFirstIncome(int[] nums) {
            try
            {
                Console.WriteLine("The first income is: " + nums[0]);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            finally {
                Console.WriteLine("END");
            }
        }

    }

    class Shipment
    {
        public string CourierService { get; set; }

        private string originAdress; // field
        public string OriginAddress {  // property
            get { return originAdress; }
            set
            {
                if (string.IsNullOrEmpty(value)) {
                    throw new ArgumentNullException("Empty origin adrress");
                }
                originAdress = value;
            }
        }

        public void getInfo()
        {
            Console.WriteLine($"Shipment info -> courier service: {CourierService} origin address: {OriginAddress}");
        }

        public Shipment(string courierService)
        {
            CourierService = courierService;
        }
    }

    // inheritance
    class InstantShipment: Shipment {
        public string Driver { get; set; }

        public InstantShipment(string courierService, string driver)
            : base(courierService) { 
            Driver = driver;
        }

        // overidding
        public void getInfo()
        {
            Console.WriteLine($"Instant shipment info -> courier service: {CourierService} origin address: {OriginAddress} driver: {Driver}");
        }
    }

    // abstract class
    abstract class Payment
    {
        // abstract methods
        public abstract void createPayment();

        // reguler propery
        public string OrderID { get; set; }

        // constructor
        protected Payment(string orderID)
        {
            OrderID = orderID;
        }
    }

    class MyPay : Payment {

        public MyPay(string orderID) : base(orderID)
        {
        }

        public override void createPayment() {
            Console.WriteLine("Successfully create payment. Order ID:" + OrderID);
        }
    }

    // Interface
    interface Order { 
        void createOrder();
    }

    class OrderOnline : Order { 

        // ENUM
        enum Status
        {
            PENDING,
            SUCCESS,
        }
        public void createOrder()
        {
            Console.WriteLine("Successfully create order online. status: " + Status.PENDING);
        }
    }

}