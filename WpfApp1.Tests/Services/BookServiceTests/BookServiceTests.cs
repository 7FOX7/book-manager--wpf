using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.Data;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.Tests.Services.BookServiceTests
{
    public partial class BookServiceTests
    {
        private static AppDbContext CreateContext()
        {
            // db will be recreated during different method calls
            return new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options
            ); 
        }
    }
}
