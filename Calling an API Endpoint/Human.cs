using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Net.Http;

namespace human
{
    public class Person
    {
        public string name { get; set; }
        public int? age { get; set; }
        public int count { get; set; }
        // adds all the varibles into one string.
        public override string ToString()
        {
            return "Name " + name + " / Age: " + age + " / Number of People: " + count;

        }
        
    }
}