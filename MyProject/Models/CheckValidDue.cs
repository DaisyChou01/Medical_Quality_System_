using System.ComponentModel.DataAnnotations;

namespace MyProject.Models
{
    public class CheckValidDue : ValidationAttribute
    {
        public CheckValidDue()
        {
            ErrorMessage = "預計完成日期不可早於今日";
        }
        public override bool IsValid(object? value)
        {
            //if (value is DateTime dueDate)
            //{
            //    return dueDate.Date >= DateTime.Now.Date;
            //}

            if (value is DateOnly dueDate)
            {
                return dueDate >= DateOnly.FromDateTime(DateTime.Today);
            }

            return false;
        }
    }
}
