using System;
using System.Collections.Generic;
using System.Text;

namespace SVUBackEnd
{
    public abstract class Person
    {
        private static int _lastId = 0;
        private int _id;

        public int Id
        {
            get
            {
                if (_id == 0)
                {
                    _id = ++_lastId;
                }
                return _id;
            }
        }

        public string FullName { get; set; }

        private string _email;
        public string Email
        {
            get { return _email; }
            set
            {
                if (value.Contains("@"))
                {
                    _email = value;
                }
                else
                {
                    throw new ArgumentException("Invalid email address.");
                }
            }
        }

        protected Person(string name, string email)
        {
            FullName = name;
            Email = email;
        }

        public abstract string GetRoleDescription();

        public virtual void DisplayProfile()
        {
            Console.WriteLine($"Your ID is: {Id},\nYour Name is: {FullName},\nYour Email is: {Email}");
            Console.WriteLine($"Role: {GetRoleDescription()}");
        }
    }
}