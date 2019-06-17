namespace Clinic.DB.Entitities
{
    public class Role : BaseEntity
    {
        public string Name { get; set; }
        /* Patient */
        public bool CanViewPatient { get; set; }
        public bool CanEditPatient { get; set; }
        public bool CanDeletePatient { get; set; }
        /* Therapist */
        public bool CanViewTherapist { get; set; }
        public bool CanEditTherapist { get; set; }
        public bool CanDeleteTherapist { get; set; }
        /* Clinic */
        public bool CanEditClinicOpeningHours { get; set; }
        public bool CanEditClinicPicture { get; set; }
        public bool CanEditClinicText { get; set; }
        /* Appointment */
        public bool CanEditAppointment { get; set; }
        public bool CanViewAnotherTherapistsAppointment { get; set; }
        public bool CanDeleteAppointment { get; set; }
    }
}
