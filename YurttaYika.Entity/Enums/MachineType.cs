using System.ComponentModel.DataAnnotations;

namespace YurttaYika.Entity.Enums
{
    public enum MachineType
    {
        [Display(Name = "Yıkama")]
        Washing,

        [Display(Name = "Kurutma")]
        Drying
    }
}