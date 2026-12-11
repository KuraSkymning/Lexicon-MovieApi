namespace MovieApi.DTOs
{
    public class PersonFilter
    {
        /// <summary>Filtrera efter del av namn.</summary>
        public string? Name { get; set; }
        /// <summary>Filtrera efter födelseår.</summary>
        public int? BirthYear { get; set; }
    }
}
