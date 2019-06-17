namespace Clinic.DAL.Dtos
{
    public class RoleDto
    {
        public string Name { get; set; }
        public bool CanViewPatient { get; set; }
        public bool CanEditPatient { get; set; }
        public bool CanDeletePatient { get; set; }
        public bool CanViewTherapist { get; set; }
        public bool CanEditTherapist { get; set; }
        public bool CanDeleteTherapist { get; set; }
        public bool CanEditClinicOpeningHours { get; set; }
        public bool CanEditClinicPicture { get; set; }
        public bool CanEditClinicText { get; set; }
        public bool CanEditAppointment { get; set; }
        public bool CanViewAnotherTherapistsAppointment { get; set; }
        public bool CanDeleteAppointment { get; set; }
    }
}
