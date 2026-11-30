using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace RestBlaaBogLib
{
	[Table("EmployeeRole")]
	public class EmployeeRole
	{
		[Key]
		[Column("Id")]
		public int Id { get; set; }

		[Column("RoleName")]
		[Required]
		public string RoleName { get; set; } = string.Empty;
	}
}
