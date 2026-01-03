using school.Abstracts;

namespace school.Class
{
    public class Teacher : People
    {
        public decimal Salary { get; set; }
        public Teacher(int id, string name, int age, decimal salary, int shares) : base(id, name, age)
        {
            Salary = salary;
            Shares = shares;
        }
        public decimal Shares { get; set; }
     
        public decimal CalculateSalary()
        {
            decimal result;
            result = Salary + (Shares * 10);
            return result;
        }
       

        public decimal CalculateBounas()
        {

            decimal result;
            result = 200 + CalculateSalary();
            return result;
        }
        public override string DisplayPeopleDetails()
        {
            return base.DisplayPeopleDetails() + $" Salary: {Salary} , Shares: {Shares}";
        }

      
        
           
        
    }
}
