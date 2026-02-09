namespace NutritionalRecipeBook.Domain.Models
{
    public class MultimediaFile : IDisposable
    {
        public string Name { get; set; }

        public Stream Content { get; set; }

        public string ContentType { get; set; }

        public string Extension { get; set; }

        public string GetFullName()
        {
            return $"{Name}{Extension}";
        }

        public void Dispose()
        {
            Content?.Dispose();
        }
    }
}