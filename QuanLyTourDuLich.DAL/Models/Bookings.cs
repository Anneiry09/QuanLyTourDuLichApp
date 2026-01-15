namespace QuanLyTourDuLich.DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Bookings
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Bookings()
        {
            Ratings = new HashSet<Ratings>();
        }
        [Key]
        public int BookingID { get; set; }

        [Required]
        [StringLength(10)]
        public string ID_user { get; set; }

        public int TourID { get; set; }

        public int NumberOfPeople { get; set; }

        public decimal TotalPrice { get; set; }

        public DateTime BookingDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; }
        public virtual Tours Tours { get; set; }
        public bool IsRated { get; set; }

        public virtual User_tour User_tour { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Ratings> Ratings { get; set; }
    }
}
