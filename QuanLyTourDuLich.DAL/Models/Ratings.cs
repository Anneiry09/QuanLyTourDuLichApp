namespace QuanLyTourDuLich.DAL.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Ratings")]
    public partial class Ratings
    {
        [Key]
        public int RatingID { get; set; }

        public int BookingID { get; set; }

        [Required]
        [StringLength(10)]
        public string UserID { get; set; }

        public int TourID { get; set; }

        public int RatingScore { get; set; }

        public string Comment { get; set; }

        public DateTime RatingDate { get; set; }

        [ForeignKey("BookingID")]
        public virtual Bookings Booking { get; set; }

        [ForeignKey("UserID")]
        public virtual User_tour User_tour { get; set; }

        [ForeignKey("TourID")]
        public virtual Tours Tour { get; set; }
    }
}