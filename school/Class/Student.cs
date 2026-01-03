

using school.Abstracts;
using school.Interfaces;

namespace school.Class
{
    public class Student : People , Interface1
    {
        public int Materials { get; set; }
        public int Fees { get; set; }
        public Student(int id, string name, int age , int fees , int materials) : base(id, name, age) 
        {
            Fees = fees;
            Materials = materials;
        }
     
      
        public decimal Calculatefees()
        {
            decimal result;
             result = Fees + (Materials * 10);
            return result;
        }
      
       
        public decimal CalculateDiscount(decimal Discount)
        {

            decimal result;
            result =Calculatefees() - Discount;
            return result;
        }
        public override string DisplayPeopleDetails()
        {
            return base.DisplayPeopleDetails() + $" Fees: {Fees} , Materials: {Materials}";
        }
    }
}
