namespace RefugeManager.Api.Models.Dtos.GetDto
{
    public class GetAnimalDto
    {
        public int AnimalId { get; set; }
        public string Nom { get; set; }
        public int? Age { get; set; }
        public string Espece { get; set; }
        public string? SecteurNom { get; set; }
        public List<GetFaDto> Fas { get; set; } = new();
    }
}
