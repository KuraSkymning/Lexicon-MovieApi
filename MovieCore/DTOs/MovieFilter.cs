namespace MovieApi.DTOs
{
    public class MovieFilter
    {
        /// <summary>Filtrera efter del av titel.</summary>
        public string? Title { get; set; }
        /// <summary>Filtrera efter genre.</summary>
        public string? Genre { get; set; }
        /// <summary>Filtrera efter år.</summary>
        public int? Year { get; set; }
        /// <summary>Filtrera efter land.</summary>
        public string? Country { get; set; }
        /// <summary>Filtrera efter regissörsnamn.</summary>
        public string? Director { get; set; }
        /// <summary>Filtrera efter skådespelarnamn.</summary>
        public string? Actor { get; set; }
        /// <summary>Filtrera efter språk.</summary>
        public string? Language { get; set; }
    }
}
