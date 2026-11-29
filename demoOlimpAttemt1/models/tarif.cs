namespace demoOlimpAttemt1.models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tarif")]
    public partial class tarif
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public tarif()
        {
            contracts = new HashSet<contracts>();
        }

        [Key]
        public int id_tarif { get; set; }

        [Required]
        [StringLength(50)]
        public string tarif_name { get; set; }

        public int min_quan { get; set; }

        public int gb_quan { get; set; }

        public int sms_quan { get; set; }

        public int add_min_id { get; set; }

        public int add_gb_id { get; set; }

        public int add_sms_id { get; set; }

        public int cost { get; set; }

        public virtual additional_gb additional_gb { get; set; }

        public virtual additional_min additional_min { get; set; }

        public virtual additional_sms additional_sms { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<contracts> contracts { get; set; }
    }
}
