using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC.models
{
    public class student
    {
        public int id {  get; set; }
        public string name { get; set; }
        public int age { get; set; }
        public string? address { get; set; }

        public override string ToString()
        {
            return $"{id} - {name} - {age}";
        }

    }
}
