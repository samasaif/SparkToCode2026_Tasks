using EFCoreProject.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreProject
{
    public class ProjectContext : DbContext //oop inhertance
    {
        //1- register models
        

        //2- connect to database
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
                "Server=localhost,1433;Database=CompanyProjectDB;User Id=sa;Password=Sama@12345;TrustServerCertificate=True;"
            );
        }
    }
}