namespace demoOlimpAttemt1.models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class users
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public users()
        {
            contracts = new HashSet<contracts>();
        }

        [Key]
        public int id_user { get; set; }

        [Required]
        [StringLength(50)]
        public string name { get; set; }

        [Required]
        [StringLength(50)]
        public string s_name { get; set; }

        [Required]
        [StringLength(50)]
        public string l_name { get; set; }

        [Column(TypeName = "date")]
        public DateTime birthday { get; set; }

        [Required]
        [StringLength(4)]
        public string passport_seria { get; set; }

        [Required]
        [StringLength(6)]
        public string passport_number { get; set; }

        [Required]
        [StringLength(200)]
        public string passport_given_by { get; set; }

        [Required]
        [StringLength(10)]
        public string passport_given_date { get; set; }

        [Required]
        [StringLength(150)]
        public string address { get; set; }

        [Required]
        [StringLength(50)]
        public string phone_number { get; set; }

        [Required]
        [StringLength(50)]
        public string login { get; set; }

        [Required]
        [StringLength(50)]
        public string password { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<contracts> contracts { get; set; }
    }
}
