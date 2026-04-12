using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.Data;

namespace WpfApp1.Tests.Services.AuthServiceTests
{
    public partial class AuthServiceTests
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
