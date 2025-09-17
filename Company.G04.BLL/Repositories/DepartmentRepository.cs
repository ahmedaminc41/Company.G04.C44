using Company.G04.BLL.Interfaces;
using Company.G04.DAL.Data.Contexts;
using Company.G04.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.G04.BLL.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly CompanyDbContext _context; // null
        public DepartmentRepository(CompanyDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Department> GetAll()
        {
            var departments = _context.Departments.ToList();

            return departments;
        }

        public Department? Get(int id)
        {
            var department = _context.Departments.Find(id);
            return department;
        }

        public int Add(Department entity)
        {
            _context.Add(entity);
            return _context.SaveChanges();
        }

        public int Update(Department entity)
        {
            _context.Update(entity);
            return _context.SaveChanges();
        }
        public int Delete(Department entity)
        {
            _context.Remove(entity);
            return _context.SaveChanges();
        }





    }
}
