using System;
using System.Drawing;

//PersonsParams.cs
namespace School
{
    public class ParentParams
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Patronymic { get; set; }
        public DateTime? Birthday { private get; set; }
        public string GetBirthday()
        {
            return Birthday?.Date.ToString("yyyy-MM-dd");
        }
        public DateTime GetBirthdayDate()
        {
            return Birthday.Value;
        }
        public string Phone { get; set; }
        public bool? Gender { get; set; }
        public string AddressJob { get; set; }
        public ParentParams()
        {
            Name = Surname = Patronymic = Phone = AddressJob = null;
            Birthday = null;
            Gender = null;
        }
        public virtual bool IsEmptyParams()
        {
            return Surname.Length == 0 || Name.Length == 0
                || Patronymic.Length == 0 || Phone.Length == 0
                || AddressJob.Length == 0;
        }
    }
    public class PupilParams : ParentParams
    {
        public int ClassId { get; set; }
        public bool? Benefit { get; set; }
        public int[] Parents { get; set; }
        public Image Photo { get; set; }
        public PupilParams() : base()
        {
            ClassId = -1;
            Benefit = null;
            Parents = null;
            Photo = null;
        }
        public override bool IsEmptyParams()
        {
            return base.IsEmptyParams() || ClassId < 0 || Parents.Length == 0;
        }
    }
    public class EmployeeParams : ParentParams
    {
        public string Email { get; set; }
        public int Hiring { get; set; }
        public int Experience { get; set; }
        public Image Photo { get; set; }
        public EmployeeParams() : base()
        {
            Email = null;
            Hiring = Experience - 1;
            Photo = null;
        }
        public override bool IsEmptyParams()
        {
            return base.IsEmptyParams() || Email.Length == 0;
        }
    }
}
