namespace NutritionalRecipeBook.Application.Interfaces
{
    public interface IExportRecipesService
    {
        public byte[] Export(IEnumerable<int> ids);
    }
}