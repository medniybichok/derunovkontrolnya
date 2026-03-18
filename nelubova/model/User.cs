using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace derunov.model
{
    public static class User
    {
        public static int Id { get; set; }
        public static string Login { get; set; }
        public static string FirstName { get; set; }
        public static string SecondName { get; set; }
        public static string MiddleName { get; set; }
        public static string Role { get; set; }

        public static string GetFullName()
        {
            return $"{SecondName} {FirstName} {MiddleName}";
        }
    }
}
