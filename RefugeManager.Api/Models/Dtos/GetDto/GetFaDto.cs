namespace RefugeManager.Api.Models.Dtos.GetDto
{
    public class GetFaDto
    {
        public int FaId { get; set; }
        public int AnimalId { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime? DateFin { get; set; }
    }
}
