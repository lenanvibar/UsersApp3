using System;
using System.ComponentModel.DataAnnotations;


namespace UsersApp.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        [Required]
        public string? TicketTo { get; set; } = string.Empty;

        [Required]
        public string? Contact { get; set; } = string.Empty;

        [Required]
        public string Summary { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;
   
        public string? AssignedTo { get; set; } = string.Empty;

        [Required]
        public string Priority { get; set; } = string.Empty;

       
        public string Category { get; set; } = string.Empty;
       
        public string? Location { get; set; } = string.Empty;



        


        public string? FilePath { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
