using AutoMapper;
using NutritionalRecipeBook.Application.DTOs;
using NutritionalRecipeBook.Application.Interfaces;
using NutritionalRecipeBook.Domain.Entities;
using NutritionalRecipeBook.Infrastructure.Interfaces;

namespace NutritionalRecipeBook.Application.Services
{
    public class ShoppingListService : IShoppingListService
    {
        private readonly IShoppingListRepository _shoppingListRepository;
        private readonly IUnitOfWorkService _unitOfWorkService;
        private readonly IMapper _mapper;

        public ShoppingListService(
            IShoppingListRepository shoppingListRepository,
            IUnitOfWorkService unitOfWorkService,
            IMapper mapper)
        {
            _shoppingListRepository = shoppingListRepository;
            _unitOfWorkService = unitOfWorkService;
            _mapper = mapper;
        }

        public ShoppingList GetByUserId(string userId)
        {
            var userShoppingList = _shoppingListRepository.GetByUserId(userId);

            return userShoppingList;
        }

        public async Task<ShoppingList> AddIngredientsAsync(string userId, IEnumerable<ShoppingListIngredientDTO> ingredients)
        {
            var userShoppingList = GetByUserId(userId);
            var isShoppingListCreated = false;

            if (userShoppingList == null)
            {
                isShoppingListCreated = true;
                userShoppingList = new ShoppingList
                {
                    UserId = userId,
                    ShoppingListIngredients = new List<ShoppingListIngredient>()
                };
            }

            var shoppingListIngredientsToAdd = _mapper.Map<IEnumerable<ShoppingListIngredient>>(ingredients);
            AggregateIngredients(userShoppingList, shoppingListIngredientsToAdd);

            if (isShoppingListCreated)
            {
                userShoppingList = _shoppingListRepository.Add(userShoppingList);
            }
            else
            {
                userShoppingList = _shoppingListRepository.Update(userShoppingList);
            }

            await _unitOfWorkService.SaveChangesAsync();

            return userShoppingList;
        }

        private void AggregateIngredients(ShoppingList shoppingList, IEnumerable<ShoppingListIngredient> ingredientsToAdd)
        {
            foreach (var ingredientToAdd in ingredientsToAdd)
            {
                var existingIngredient = shoppingList.ShoppingListIngredients.FirstOrDefault(ingredient =>
                    ingredient.IngredientName.ToLower() == ingredientToAdd.IngredientName.ToLower() &&
                    ingredient.Measurement == ingredientToAdd.Measurement);

                if (existingIngredient == null)
                {
                    shoppingList.ShoppingListIngredients.Add(ingredientToAdd);

                    continue;
                }

                existingIngredient.Quantity += ingredientToAdd.Quantity;
            }
        }
    }
}