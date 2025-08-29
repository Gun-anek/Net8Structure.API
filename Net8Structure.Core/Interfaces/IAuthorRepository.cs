using Net8Structure.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Net8Structure.Core.Interfaces;

public interface IAuthorRepository
{
    IEnumerable<Author> GetAuthors();
    IEnumerable<Course> GetCourses();
}
