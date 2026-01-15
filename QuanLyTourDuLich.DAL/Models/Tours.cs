namespace QuanLyTourDuLich.DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Tours
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Tours()
        {
            Bookings = new HashSet<Bookings>();
        }

        [Key]
        public int TourID { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        public string Description { get; set; }

        public decimal BasePrice { get; set; }

        public DateTime StartDate { get; set; }

        public int DurationDays { get; set; }

        public string DeparturePoint { get; set; }

        public int AvailableSlots { get; set; }

        [StringLength(500)]
        public string ImageUrl { get; set; }

        public int DestinationID { get; set; }
        public bool IsActive { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Bookings> Bookings { get; set; }

        public virtual Destinations Destinations { get; set; }
     
    }
}
