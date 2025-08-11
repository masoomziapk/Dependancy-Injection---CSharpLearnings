using System;
using Dependancy_Injection.Models;

namespace Dependancy_Injection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person person = new Person();
            person.TakeRefuge();
            person.Study();
            person.GetTreatment();
        }
    }
}