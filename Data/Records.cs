using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_11._1.Data
{
    public class Records
    {
        public static BookContext context = new BookContext(new Microsoft.EntityFrameworkCore.DbContextOptions<BookContext>());
    }
}
