using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp5.models
{

    public class Review
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Text { get; set; }
        public int Rating { get; set; }
    }

    public class UserListBook : Books
    {
        public string ListType { get; set; } 
    }
}