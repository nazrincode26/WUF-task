namespace WUF_task.Models
{
    public class Members
    {
            public int Id { get; set; }

            public string Name { get; set; } 

            public string Surname { get; set; } 

            public string Email { get; set; } 

            public decimal Salary { get; set; } 

            public int PositionId { get; set; }
            public Position Position { get; set; }
        }
    }

