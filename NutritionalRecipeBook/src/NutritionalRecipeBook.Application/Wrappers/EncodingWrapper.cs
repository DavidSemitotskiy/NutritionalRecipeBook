using System.Text;
using NutritionalRecipeBook.Application.Interfaces;

namespace NutritionalRecipeBook.Application.Wrappers
{
    public class EncodingWrapper : IEncoding
    {
        public byte[] GetBytes(string data)
        {
            return Encoding.UTF8.GetBytes(data);
        }
    }
}