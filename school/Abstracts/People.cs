namespace school.Abstracts
{
    public abstract class People
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
        public People(int id, string name,int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }
        public virtual string DisplayPeopleDetails()
        {
            return $"ID: {Id}, Name: {Name}, Age: {Age}, ";
        }
   
    }
}
