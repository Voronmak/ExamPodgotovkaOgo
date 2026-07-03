using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace экзамен.Новая_папка
{
    internal class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Cash { get; set; }

        public DateTime HireDate { get; set; }

        public int PositionId { get; set; }
        [ForeignKey(nameof(PositionId))]
        public Position? Position { get; set; }
    }
}
