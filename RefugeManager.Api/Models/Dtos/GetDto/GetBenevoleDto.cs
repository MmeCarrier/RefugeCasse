namespace RefugeManager.Api.Models.Dtos.GetDto
{
    public class GetBenevoleDto
    {
        public int BenevoleId { get; set; }
        public string Prenom { get; set; }
        public string? Nom { get; set; }
        public string Tel { get; set; }
        public bool EstResponsable { get; set; }
        public string? SecteurNom { get; set; }
        public List<GetFaDto> Fas { get; set; } = new();
    }
}
