using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContosoUniversity.Models
{
	public class Instructor
	{
		public int ID { get; set; }

		[Required]
		[Display(Name = "Фамилия")]
		[StringLength(50)]
		[RegularExpression(@"^[A-ZА-Я]+[a-zа-я]*$")]
		public string LastName { get; set; }

		[Required]
		[Display(Name = "Имя")]
		[StringLength(50)]
		[RegularExpression(@"^[A-ZА-Я]+[a-zа-я]*$")]
		public string FirstName{ get; set; }

		[Required]
		[Display(Name = "Дата трудоустройства")]
		[DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
		public DateTime HireDate { get; set; }


		//Calculated properties:
		[DisplayName("Инструктор")]
		public string FullName
		{
			get => $"{LastName} {FirstName}";
		}

		//Navigation properties:
		public ICollection<CourseAssignment> CourseAssignments { get; set; }
		public OfficeAssignment OfficeAssignment { get; set; }
	}
}
