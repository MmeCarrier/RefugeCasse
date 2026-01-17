using System.ComponentModel.DataAnnotations;

namespace RefugeManager.Api.Models.Dtos
{
    public class UpdateBenevoleDto
    {
        [Required]
        public int BenevoleId { get; set; }
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Prenom { get; set; }
        public string? Nom { get; set; }
        [Required]
        [StringLength(15, MinimumLength = 10)]
        public string Tel { get; set; }
        public string? Adresse { get; set; }
        [Required]
        public bool EstResponsable { get; set; }
        [Required]
        public bool FormeFerme { get; set; }
        [Required]
        public bool FormeReptile { get; set; }
        [Required]
        public bool FormeContrat { get; set; }
        public int SecteurId { get; set; }
        //public int? FaId { get; set; }
           
    }
}
