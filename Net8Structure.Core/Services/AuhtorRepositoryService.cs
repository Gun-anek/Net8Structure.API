using Microsoft.EntityFrameworkCore;
using Net8Structure.Core.Interfaces;
using Net8Structure.Domain.Models;
using Net8Structure.Infra.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Net8Structure.Core.Services;

public class AuhtorRepositoryService : IAuthorRepository
{
    private readonly Infra.Database.DbContext _context;
    public AuhtorRepositoryService(Infra.Database.DbContext context)
    {
        _context = context;
    }

    public IEnumerable<Author> GetAuthors()
    {
        var data = _context.Authors.ToList();
        return data;
    }

    public IEnumerable<Course> GetCourses()
    {
        var data = _context.Courses.ToList();
        return data;
    }
}
