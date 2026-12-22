using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session05.Smart_Delivery_Management_System
{
    internal class Driver
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }

        public Driver(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
        }
    }
}
