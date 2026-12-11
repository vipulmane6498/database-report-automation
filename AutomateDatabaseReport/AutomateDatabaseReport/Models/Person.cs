namespace AutomateDatabaseReport.Models
{
    public class Person
    {

        public Guid PersonID { get; set; }
        public required string PersonName { get; set; }
        public required string Email { get; set; }

        public required string Address { get; set;}


    }
}
