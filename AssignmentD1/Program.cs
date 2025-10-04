namespace AssignmentD1
{
    public class Employee
    {
        //private fields 
        private string name;
        private int empNo;
        private decimal basic;
        private short depNo;

        //properties with validation 
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("Name cannot be blank!");
                name = value;
            }
        }
        public int EmpNo
        {
            get
            {
                return empNo;
            }
            set
            {
                if (value < 0)
                    throw new Exception("emp no shoulbe greater then zero");
                empNo = value;

            }
        }

        public decimal Basic
        {
            get { return basic; }
            set
            {
                if (value < 10000 || value > 100000)
                    throw new Exception("Basic salary must be between 10,000 and 1,00,000!");
                basic = value;
            }
        }
        public short DeptNo
        {
            get
            {
                return depNo;
            }
            set
            {
                if (value < 0)
                    throw new Exception("DeptNo must be greater than zero");
                depNo = value;
            }
        }

        //method to calculate salary

        public decimal GetNetSalary()
        {
            decimal hra = 0.2m * Basic;   // 20% of Basic
            decimal da = 0.1m * Basic;    // 10% of Basic
            decimal pf = 0.05m * Basic;   // 5% deduction
            decimal netSalary = Basic + hra + da - pf;
            return netSalary;


        }

        //constructor
        public Employee(int empNo, string name, decimal basic, short depNo)
        {
            EmpNo = empNo;
            Name = name;
            Basic = basic;
            DeptNo = depNo;
        }

        public void Dispaly()
        {
            Console.WriteLine($"Employee No:{EmpNo}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"DeptNo:{DeptNo}");
            Console.WriteLine($"Net Salary:{GetNetSalary()}");

        }
    }


    internal class Program
    {
        static void Main()
        {
            try
            {
                Employee emp = new Employee(101, "Sandip", 12000, 10);
                emp.Dispaly();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

    }
}
