using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace RestBlaaBogLib
{
	[Table("SchoolEmployee")]
	public class Employee
	{
		[Key]
		[Column("Id")]
		public int Id { get; set; }

		[ForeignKey(nameof(Skole))]
		[Column("SchoolId")]
		public int SchoolID { get; set; }

		[Column("RoleId")]
		public int RoleID { get; set; }

		[ForeignKey(nameof(RoleID))]
		public EmployeeRole Role { get; set; } = null!;

		[Column("Name")]
		[Required]
		public string Name { get; set; }

		[Column("Email")]
		public string? Email { get; set; }

		[Column("PhoneNumber")]
		public string? PhoneNumber { get; set; }
		
		[Column("YearAppointed")]
		public int? YearAppointed { get; set; }

		[Column("YearEmployed")]
		public int? YearEmployed { get; set; }

		[Column("Other")]
		public string? Other { get; set; }

		[Column("ImageUrl")]
		public byte[]? ImageUrl { get; set; }

		[JsonIgnore]
		public School Skole { get; set; } = null!;

		public Employee() { }

		public Employee(int schoolID, int roleID, string name, string? email, string? phoneNumber, int? yearAppointed, int? yearEmployed, string? other, byte[]? imageUrl, School skole, EmployeeRole employeeRole)
		{
			SchoolID = schoolID;
			RoleID = roleID;
			Name = name;
			Email = email;
			PhoneNumber = phoneNumber;
			YearAppointed = yearAppointed;
			YearEmployed = yearEmployed;
			Other = other;
			ImageUrl = imageUrl;
			Skole = skole;
		}
	}
}
