using System;
using System.Collections.Generic;
using System.Text;

namespace DataBase.Models
{
    public class Subscription
    {
        public Guid Id { get; set; }

        public Guid FlatId { get; set; }

        public Guid SubscriberId { get; set; }
    }
}
