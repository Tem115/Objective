using System;
using System.Collections.Generic;
using System.Text;

namespace DataBase.Models
{
    public class Subscriber
    {
        public Guid Id { get; set; }

        public required string Email { get; set; }
    }
}
